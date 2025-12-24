using Edenlab.Creatio.Abstractions;
using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.SchemaManagers;
using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Id3.Orders.Commands;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Expertus.Creatio.Data.Integrations.Id3;
using Expertus.Creatio.Data.Orders;
using MediatR;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terrasoft.Core.Entities;

namespace Expertus.Creatio.Core.Features.Id3.Orders.Handlers;

public class CreateId3OrderHandler : IRequestHandler<CreateId3OrderCommand, Guid>
{
    private readonly IDbContext _dbContext;
    private readonly IDateTimeService _dateTimeService;
    private readonly IUserContext _userContext;
    private readonly ISysSettingsService _sysSettingsService;
    private Guid _contactId;
    private decimal _sumAmount;
    private decimal _sumAmountVat;
    private decimal _sumAmountWithoutVat;
    private readonly IEntitySchemaManager _entitySchemaManager;
    private readonly ILocalizationStorage _localizationStorage;

    public CreateId3OrderHandler(
        IDbContext dbContext,
        IDateTimeService dateTimeService,
        IUserContext userContext,
        ISysSettingsService sysSettingsService,
        IEntitySchemaManager entitySchemaManager,
        ILocalizationStorage localizationStorage)
    {
        _dbContext = dbContext;
        _dateTimeService = dateTimeService;
        _userContext = userContext;
        _sysSettingsService = sysSettingsService;
        _entitySchemaManager = entitySchemaManager;
        _localizationStorage = localizationStorage;
    }

    public async Task<Guid> Handle(CreateId3OrderCommand request, CancellationToken cancellationToken)
    {
        if (await _dbContext.Orders.AnyAsync(x => x.Number == request.Number, cancellationToken: cancellationToken))
        {
            throw new BusinessException(
                $"Order with {request.Number} number already exists",
                Id3Constants.ErrorCodes.OrderAlreadyExists);
        }

        var createdContacts = new List<Contact>();
        var order = await CreateOrderAsync(request, createdContacts, cancellationToken);
        await CreateOrderProductsAsync(order.Id, request.Items, createdContacts, cancellationToken);
        SetCalculatedSumAmount(order);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return order.Id;
        }
        catch (RequiredColumnsEmptyValuesException)
        {
            throw new BusinessException(
                "Order or its related entities have missing required column values.",
                Id3Constants.ErrorCodes.EmptyRequiredColumnValues);
        }
    }

    private async Task<Order> CreateOrderAsync(
        CreateId3OrderCommand request,
        IList<Contact> createdContacts,
        CancellationToken cancellationToken)
    {
        var order = new Order
        {
            Number = request.Number,
            PaymentStatusId = DbConst.Payments.Statuses.PaymentWaiting,
            OwnerId = _userContext.CurrentUser.ContactId,
            SourceOrderId = DbConst.Orders.Sources.OnlineShop,
            BtcDateFrom = _dateTimeService.UtcNow
        };
        if (request.OnlinePay ?? false)
        {
            order.BtcPaymentMethodId = DbConst.Payments.Methods.Postpay;
            order.BtcStatusGLId = DbConst.Orders.GlStatuses.Approved;
            order.BtcOrderStageId = DbConst.Orders.Stages.ClosedSuccessfully;
            order.BtcDateGaranty = _dateTimeService.Now.AddDays(30);
            order.BtcDateOfApproval = _dateTimeService.Now;
        }
        else
        {
            order.BtcPaymentMethodId = DbConst.Payments.Methods.Advance;
            order.BtcOrderStageId = DbConst.Orders.Stages.InvoiceSent;
        }

        var contact = await FindContactAsync(request.UserId, request.Email, cancellationToken);
        var newContact = contact is null;

        contact ??= CreateContact(request, createdContacts);
        _contactId = contact.Id;

        order.ContactId = contact.Id;
        order.AccountId = await GetOrCreateAccountAsync(request, cancellationToken);
        var organizationId = await FetchLotOrganizationIdAsync(request.Items.First().Id, cancellationToken);
        order.BtcOrganizationId = organizationId;
        order.BtcOurDetailsId = await FetchOurDetailsIdAsync(organizationId, cancellationToken);

        await CreateContactCommunicationAsync(newContact, request.Phone, cancellationToken);
        await MergeContactAddressAsync(newContact, request.Delivery, cancellationToken);

        _dbContext.Orders.Add(order);

        return order;
    }

    private async Task<Contact?> FindContactAsync(string? userId, string? email, CancellationToken cancellationToken)
    {
        var query = _dbContext.Contacts
            .Select(x => new Contact { Id = x.Id, Email = x.Email });
        return !string.IsNullOrEmpty(userId)
            ? await query.FirstOrDefaultAsync(x => x.BtcBitrixId == userId || x.Email == email, cancellationToken)
            : await query.FirstOrDefaultAsync(x => x.Email == email, cancellationToken);
    }

    private Contact CreateContact(CreateId3OrderCommand request, IList<Contact> createdContact)
    {
        var contact = new Contact
        {
            GivenName = request.FirstName,
            Surname = request.LastName,
            BtcBitrixId = request.UserId,
            Email = request.Email,
            MobilePhone = request.Phone
        };
        _dbContext.Contacts.Add(contact);
        createdContact.Add(contact);
        return contact;
    }

    private async Task<Guid?> GetOrCreateAccountAsync(CreateId3OrderCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(request.Edrpou))
        {
            return null;
        }

        var accountId = await _dbContext.Accounts
            .Where(x => x.BtcEDRPOU1 == request.Edrpou)
            .Select(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (accountId != Guid.Empty)
        {
            return accountId;
        }

        var newAccount = new Account
        {
            Name = request.Company!,
            BtcEDRPOU1 = request.Edrpou!
        };
        _dbContext.Accounts.Add(newAccount);
        return newAccount.Id;
    }

    private async Task<ContactAddress?> FetchContactAddressForPublicationAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.ContactAddresses
            .FirstOrDefaultAsync(
                x => x.ContactId == _contactId && x.AddressTypeId == DbConst.Addresses.Types.ForPublications,
                cancellationToken);
    }

    private static bool GetIsAddressSame(ContactAddress currentAddress, CreateOrderDeliveryDto request)
    {
        return
            currentAddress.BtcCityToStr == GetAddressToStringValue(request.City) &&
            currentAddress.BtcDistrict == GetAddressToStringValue(request.Region) &&
            currentAddress.BtcStreet == GetAddressToStringValue(request.Street) &&
            currentAddress.BtcHouse == GetAddressToStringValue(request.House) &&
            currentAddress.BtcApartment == GetAddressToStringValue(request.Apartment) &&
            currentAddress.Zip == GetAddressToStringValue(request.Postcode) &&
            currentAddress.EdlPostOfficeBox == GetAddressToStringValue(request.Box) &&
            currentAddress.EdlRecipientOrganization == GetAddressToStringValue(request.OrganizationName) &&
            currentAddress.BtcRegionToStr == GetAddressToStringValue(request.Area);
    }

    private static string GetAddressToStringValue(string? value)
    {
        return value ?? string.Empty;
    }

    private async Task MergeContactAddressAsync(bool newContact, CreateOrderDeliveryDto? deliveryDto, CancellationToken cancellationToken)
    {
        if (deliveryDto is null)
        {
            return;
        }

        var contactAddressesForPublication = newContact ? default : await FetchContactAddressForPublicationAsync(cancellationToken);

        if (contactAddressesForPublication is null)
        {
            _dbContext.ContactAddresses.Add(new ContactAddress
            {
                ContactId = _contactId,
                AddressTypeId = DbConst.Addresses.Types.ForPublications,
                BtcRegionToStr = deliveryDto.Area,
                BtcCityToStr = deliveryDto.City,
                BtcDistrict = deliveryDto.Region,
                BtcStreet = deliveryDto.Street,
                BtcHouse = deliveryDto.House,
                BtcApartment = deliveryDto.Apartment,
                Zip = deliveryDto.Postcode,
                EdlPostOfficeBox = deliveryDto.Box,
                EdlRecipientOrganization = deliveryDto.OrganizationName
            });
            return;
        }

        if (!GetIsAddressSame(contactAddressesForPublication, deliveryDto))
        {
            LogOldAddressInfo(contactAddressesForPublication);
            contactAddressesForPublication.BtcRegionToStr = deliveryDto.Area;
            contactAddressesForPublication.BtcCityToStr = deliveryDto.City;
            contactAddressesForPublication.BtcDistrict = deliveryDto.Region;
            contactAddressesForPublication.BtcStreet = deliveryDto.Street;
            contactAddressesForPublication.BtcHouse = deliveryDto.House;
            contactAddressesForPublication.BtcApartment = deliveryDto.Apartment;
            contactAddressesForPublication.Zip = deliveryDto.Postcode;
            contactAddressesForPublication.EdlPostOfficeBox = deliveryDto.Box;
            contactAddressesForPublication.EdlRecipientOrganization = deliveryDto.OrganizationName;
        }
    }

    private void LogOldAddressInfo(ContactAddress contactAddressesForPublication)
    {
        _dbContext.SocialMessages.Add(new SocialMessage
        {
            EntitySchemaUId = _entitySchemaManager.GetSchemaByName(nameof(Contact)).UId,
            EntityId = contactAddressesForPublication.ContactId,
            Message = string.Format(
                _localizationStorage.Get("id3.contacts.address_changed_message"),
                _dateTimeService.UtcNow.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                contactAddressesForPublication.FullAddress)
        });
    }

    private async Task CreateContactCommunicationAsync(bool newContact, string number, CancellationToken cancellationToken)
    {
        if (newContact)
        {
            return;
        }

        var exists = await _dbContext.ContactCommunications
            .AnyAsync(x => x.ContactId == _contactId && x.Number == number, cancellationToken);
        if (!exists)
        {
            _dbContext.ContactCommunications.Add(new ContactCommunication
            {
                ContactId = _contactId,
                CommunicationTypeId = DbConst.Communication.Types.InternetOrder,
                Number = number
            });
        }
    }

    private async Task<Guid> GetOrCreateParticipantContactIdAsync(
        CreateOrderLotParticipantDto? participant,
        IList<Contact> createdContacts,
        CancellationToken cancellationToken)
    {
        if (participant is null)
        {
            return _contactId;
        }

        var contactId = createdContacts.FirstOrDefault(x => x.Email == participant.Email)?.Id ?? Guid.Empty;
        if (contactId != Guid.Empty)
        {
            return contactId;
        }

        contactId = await _dbContext.Contacts
            .AsNoTracking()
            .Where(x => x.Email == participant.Email)
            .Select(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (contactId != Guid.Empty)
        {
            await AddPhoneCommunicationIfNotExistsAsync(contactId, participant.Phone);
            return contactId;
        }

        var contact = new Contact
        {
            GivenName = participant.FirstName,
            Surname = participant.LastName,
            Email = participant.Email,
            MobilePhone = participant.Phone
        };
        _dbContext.Contacts.Add(contact);
        createdContacts.Add(contact);
        return contact.Id;
    }

    private async Task AddPhoneCommunicationIfNotExistsAsync(Guid contactId, string phoneNumber)
    {
        var isPhoneNumberExist = await _dbContext.ContactCommunications
            .AnyAsync(x => x.ContactId == contactId && x.Number == phoneNumber);
        if (isPhoneNumberExist)
        {
            return;
        }

        var contactCommunication = new ContactCommunication
        {
            ContactId = contactId,
            Number = phoneNumber,
            CommunicationTypeId = DbConst.Communication.Types.InternetOrder
        };
        _dbContext.ContactCommunications.Add(contactCommunication);
    }

    private void SetCalculatedSumAmount(Order order)
    {
        order.Amount = _sumAmount;
        order.BtcVATSum = _sumAmountVat;
        order.BtcSummWithoutVAT = _sumAmountWithoutVat;
    }

    private async Task<Guid?> FetchLotOrganizationIdAsync(Guid lotId, CancellationToken cancellationToken)
    {
        return await _dbContext.BtcLotOrganizations
            .AsNoTracking()
            .Where(x => x.BtcBtcLotId == lotId && x.IsOnlineSaleAllowed)
            .Select(x => x.BtcOrganizationId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private async Task<Guid?> FetchOurDetailsIdAsync(Guid? accountId, CancellationToken cancellationToken)
    {
        if (accountId is null)
        {
            return null;
        }

        var recordId = await _dbContext.AccountBillingInfos
            .AsNoTracking()
            .Where(x => x.AccountId == accountId && x.EdlIsMain)
            .Select(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken);
        return recordId != Guid.Empty ? recordId : null;
    }

    private async Task CreateOrderProductsAsync(
        Guid orderId,
        IEnumerable<CreateOrderLotDto> items,
        IList<Contact> createdContacts,
        CancellationToken cancellationToken)
    {
        foreach (var item in items)
        {
            var lot = await _dbContext.Lots
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == item.Id, cancellationToken);
            if (lot is null)
            {
                throw new BusinessException($"Lot with {item.Id} Id doesn't exist", Id3Constants.ErrorCodes.LotNotExists);
            }

            var mainDials = await FetchMainDialsAsync(lot.Id, cancellationToken);
            var contactId = await GetOrCreateParticipantContactIdAsync(item.Participant, createdContacts, cancellationToken);

            foreach (var mainDial in mainDials)
            {
                var orderProduct = new OrderProduct
                {
                    OrderId = orderId,
                    BtcAddedFromProductSelection = true,
                    BtcContactId = contactId,
                    BtcDiplomReceiverId = contactId
                };
                MapOrderProductFromMainDial(orderProduct, mainDial);
                MapOrderProductFromProduct(orderProduct, mainDial.BtcNomenclature);
                MapOrderProductFromLot(orderProduct, lot);
                await SetOrderProductDatesAsync(orderProduct, mainDial, item.StartDate, cancellationToken);

                var emailCommunication = await FindContactEmailCommunicationAsync(contactId, cancellationToken);
                orderProduct.BtcContactEmailLookId = emailCommunication?.Id;
                orderProduct.BtcContactEmail = emailCommunication?.Number;

                _dbContext.OrderProducts.Add(orderProduct);

                _sumAmount += orderProduct.Amount;
                _sumAmountVat += orderProduct.TaxAmount;
                _sumAmountWithoutVat += orderProduct.BtcPriceWithoutVAT;
            }
        }
    }

    private async Task<IEnumerable<BtcMainDial>> FetchMainDialsAsync(Guid lotId, CancellationToken cancellationToken)
    {
        return await _dbContext.MainDials
            .AsNoTracking()
            .Include(x => x.BtcNomenclature)
            .Include(x => x.BtcNomenclature!.BtcLeadProduct)
            .Where(x => x.BtcLotVNaboreId == lotId && x.BtcNomenclatureId != null)
            .ToListAsync(cancellationToken);
    }

    private void MapOrderProductFromMainDial(OrderProduct orderProduct, BtcMainDial mainDial)
    {
        orderProduct.Quantity = mainDial.BtcNumber;
        orderProduct.Price = mainDial.BtcOldPrice;
        orderProduct.DiscountPercent = mainDial.BtcDiscountPercentage;
        orderProduct.DiscountAmount = mainDial.BtcDiscountSum;
        orderProduct.BtcNacinca1 = mainDial.BtcNacinca1;
        orderProduct.BtcNacinca2 = mainDial.BtcNacinca2;
        orderProduct.BtcPeriod = mainDial.BtcPeriod;
        orderProduct.BtcPeriodPlus = mainDial.BtcPeriodPlus;
        orderProduct.BtcAccessCode = mainDial.BtcComponentAccessCode;
        orderProduct.UnitId = mainDial.BtcLotUnitId;
        orderProduct.BtcVATId = mainDial.BtcPDVId;
        orderProduct.Amount = mainDial.BtcPriceWithPDV;
        orderProduct.TaxAmount = mainDial.BtcSumPDV;
        orderProduct.BtcPriceWithoutVAT = mainDial.BtcPriceWithPDV - mainDial.BtcSumPDV;
        orderProduct.BtcInterval = mainDial.BtcInterval;
    }

    private void MapOrderProductFromProduct(OrderProduct orderProduct, Product? product)
    {
        orderProduct.ProductId = product?.Id;
        orderProduct.BtcFullName = product?.BtcFullName;
        orderProduct.BtcProductTypeId = product?.BtcProductTypeId;
    }

    private void MapOrderProductFromLot(OrderProduct orderProduct, BtcLot lot)
    {
        orderProduct.BtcLotId = lot.Id;
        orderProduct.BtcSpecialIssue = lot.BtcLotSpecial;
        orderProduct.BtcAction = lot.BtcLotAction;
    }

    private async Task<ContactCommunication?> FindContactEmailCommunicationAsync(Guid contactId, CancellationToken cancellationToken)
    {
        return await _dbContext.ContactCommunications
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.ContactId == contactId && x.CommunicationTypeId == DbConst.Communication.Types.PrimaryEmail,
                cancellationToken);
    }

    private async Task<Guid?> FetchMainProductTypeIdAsync(Guid? productId, CancellationToken cancellationToken)
    {
        return await _dbContext.Products
            .AsNoTracking()
            .Where(x => x.Id == productId)
            .Select(x => x.BtcMainProductTypeId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private async Task SetOrderProductDatesAsync(
        OrderProduct orderProduct,
        BtcMainDial mainDial,
        DateTime? startDate,
        CancellationToken cancellationToken)
    {
        orderProduct.BtcDateStart = startDate;
        var productTypeId = mainDial.BtcNomenclature?.BtcProductTypeId;
        var productFormatId = mainDial.BtcNomenclature?.BtcLeadProduct?.BtcFormatProductId;
        var mainProductTypeId = await FetchMainProductTypeIdAsync(
            mainDial.BtcNomenclature?.BtcLeadProduct?.BtcMainProduct2Id,
            cancellationToken);
        var seminarsFormats = new Guid?[]
        {
            DbConst.Products.Formats.OnlineSeminar,
            DbConst.Products.Formats.OnlineSeminarRecording,
            DbConst.Products.Formats.OfflineSeminar,
            DbConst.Products.Formats.OfflineSeminarKyiv,
            DbConst.Products.Formats.OfflineSeminarUkraine,
            DbConst.Products.Formats.OnlineSeminar
        };
        if (mainProductTypeId == DbConst.Products.MainProductTypes.Seminars &&
            productTypeId == DbConst.Products.NomenclatureTypes.SeminarServices &&
            seminarsFormats.Contains(productFormatId))
        {
            var monthsCount = _sysSettingsService.GetValue<int>(SysSettingsConst.BtcNumberOfMonthsForSeminars);
            orderProduct.BtcDateFinish = startDate?.AddMonths(monthsCount);
        }
    }
}
