using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Services;

namespace Expertus.Creatio.Data.Entities;

public partial record Order
{
    public ICollection<OrderProduct> Products { get; set; } = null!;

    public void AddProductLine(OrderProduct product)
    {
        product.Order = this;

        Amount += product.Amount;
        BtcVATSum += product.TaxAmount;
        BtcSummWithoutVAT += product.BtcPriceWithoutVAT;

        Products.Add(product);
    }

    public void AddProductLineFromLot(BtcMainDial lotProduct, ISysSettingsService sysSettingsService)
    {
        if (Products.Any(x => x.BtcVATId != lotProduct.BtcPDVId &&
            x.BtcProductTypeId != DbConst.Products.NomenclatureTypes.Present &&
            lotProduct.BtcNomenclature!.BtcProductTypeId != DbConst.Products.NomenclatureTypes.Present))
        {
            throw new BusinessException("Conflict with different VATs", ErrorCodes.Validation.OrderSameVAT);
        }

        var orderProduct = new OrderProduct
        {
            BtcAddedFromProductSelection = true,
            BtcLotId = lotProduct.BtcLotVNaboreId,
            Quantity = lotProduct.BtcNumber,
            Price = lotProduct.BtcOldPrice,
            DiscountPercent = lotProduct.BtcDiscountPercentage,
            DiscountAmount = lotProduct.BtcDiscountSum,
            BtcNacinca1 = lotProduct.BtcNacinca1,
            BtcNacinca2 = lotProduct.BtcNacinca2,
            Amount = lotProduct.BtcPriceWithPDV,
            TaxAmount = lotProduct.BtcSumPDV,
            BtcPeriod = lotProduct.BtcPeriod,
            BtcPeriodPlus = lotProduct.BtcPeriodPlus,
            BtcInterval = lotProduct.BtcInterval,
            BtcAccessCode = lotProduct.BtcComponentAccessCode,
            BtcSpecialIssue = lotProduct.BtcLotVNabore?.BtcLotSpecial ?? false,
            BtcAction = lotProduct.BtcLotVNabore?.BtcLotAction ?? false,
            UnitId = lotProduct.BtcLotUnitId,
            BtcVATId = lotProduct.BtcPDVId,
            BtcContactId = ContactId,
            Product = lotProduct.BtcNomenclature,
            BtcFullName = lotProduct.BtcNomenclature?.BtcFullName,
            BtcProductTypeId = lotProduct.BtcNomenclature?.BtcProductTypeId,
            BtcContactEmailLookId = Contact?.Communications
                .FirstOrDefault(x => x.CommunicationTypeId == DbConst.Communication.Types.PrimaryEmail)?.Id
        };

        var nomenclature = lotProduct.BtcNomenclature;

        if (nomenclature is not null &&
            nomenclature.IsSeminarType() &&
            (nomenclature.BtcLeadProduct?.IsSeminarFormat() ?? false) &&
            nomenclature.BtcLeadProduct?.BtcMainProduct2?.BtcMainProductTypeId == DbConst.Products.MainProductTypes.Seminars)
        {
            var salesStart = lotProduct.BtcLotVNabore?.BtcLotStartDateSales;

            orderProduct.BtcDateStart = salesStart;
            var monthForSeminars = sysSettingsService.GetValue<int>("BtcNumberOfMonthsForSeminars");
            orderProduct.BtcDateFinish = salesStart?.AddMonths(monthForSeminars);
        }

        AddProductLine(orderProduct);
    }
}
