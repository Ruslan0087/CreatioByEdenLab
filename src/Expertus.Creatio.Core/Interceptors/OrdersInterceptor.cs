using Edenlab.Creatio.Abstractions;
using Edenlab.Creatio.EntityFramework.ChangeTracking;
using Edenlab.Creatio.EntityFramework.Interception;
using Edenlab.Creatio.MessageBus;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Contracts.Messages.Contracts;
using Expertus.Creatio.Contracts.Messages.Orders;
using Expertus.Creatio.Core.Features.Contacts.Commands;
using Expertus.Creatio.Core.Features.Contracts.Commands;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class OrdersInterceptor : BaseEntityInterceptor<Order>
{
    private readonly ICreatioBus _creatioBus;
    private readonly IMediator _mediator;
    private readonly IUserContext _userContext;
    private readonly IOrdersService _ordersService;

    public OrdersInterceptor(
        ICreatioBus creatioBus,
        IMediator mediator,
        IUserContext userContext,
        IOrdersService ordersService)
    {
        _creatioBus = creatioBus;
        _mediator = mediator;
        _userContext = userContext;
        _ordersService = ordersService;
    }

    public override async ValueTask BeforeInsertAsync(Order entity)
    {
        SetIsWarranty(entity);
        await SetNumberAsync(entity);
    }

    public override ValueTask BeforeUpdateAsync(Order entity, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        if (changedProperties.Any(x => x.Property.Name.In(nameof(Order.BtcPaymentMethodId), nameof(Order.BtcStatusGLId))))
        {
            SetIsWarranty(entity);
        }

        return default;
    }

    public override async ValueTask AfterInsertAsync(Order entity)
    {
        await UpdateContactCareerAsync(entity);
    }

    public override async ValueTask AfterUpdateAsync(
        Order entity,
        IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        await SyncContractsAsync(entity, changedProperties);
        await NotifyOrderExistsUkdInProductAsync(entity, changedProperties);

        if (changedProperties.Any(x => x.Property.Name.In(
            nameof(Order.AccountId),
            nameof(Order.ContactId))))
        {
            await UpdateContactCareerAsync(entity);
        }

        await UpdateContractGuaranteeAsync(entity, changedProperties);
    }

    private async Task UpdateContactCareerAsync(Order order)
    {
        if (order.ContactId is not null && order.AccountId is not null)
        {
            await _mediator.Send(new MergeContactCareerCommand(order.ContactId.Value, order.AccountId.Value));
        }
    }

    private static void SetIsWarranty(Order entity)
    {
        entity.BtcIsWarranty = entity.BtcPaymentMethodId == DbConst.Payments.Methods.Postpay &&
                               entity.BtcStatusGLId.In(DbConst.Orders.GlStatuses.BadDebt, DbConst.Orders.GlStatuses.ConfirmedGl);
    }

    private async Task SyncContractsAsync(Order entity, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        if (!changedProperties.Any(x => x.Property.Name.In(
                "Number",
                "OwnerId",
                "BtcOrganization",
                "BtcPaymentMethodId",
                "BtcStatusGLId",
                "BtcContractDate",
                "BtcDatePaymentOfParts1",
                "BtcDatePaymentOfParts2",
                "BtcDatePaymentOfParts3",
                "BtcDateGaranty",
                "BtcPlanDate",
                "AccountId",
                "BtcClientDetailsId",
                "ContactId",
                "BtcOrganizationId",
                "BtcOurDetailsId")))
        {
            return;
        }

        await _creatioBus.Publish(new MergeContractsFromOrderMessage(entity.Id));
    }

    private async Task NotifyOrderExistsUkdInProductAsync(
        Order order,
        IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        var paymentAmount = changedProperties.FirstOrDefault(x => x.Property.Name == "PaymentAmount");
        if (paymentAmount == default || (decimal)paymentAmount.OldValue! <= order.PaymentAmount)
        {
            return;
        }

        var message = new NotifyOrderExistsUkdInProductMessage(order.Id, _userContext.CurrentUser.ContactId!.Value);
        await _creatioBus.Publish(message);
    }

    private async Task UpdateContractGuaranteeAsync(Order order, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        if (changedProperties.Any(x => x.Property.Name == nameof(Order.BtcIsWarranty)))
        {
            await _mediator.Send(new UpdateOrderContractGuaranteeCommand(order.Id, order.BtcIsWarranty));
        }
    }

    private async Task SetNumberAsync(Order order)
    {
        if (order.SourceOrderId == DbConst.Orders.Sources.OnlineShop)
        {
            return;
        }

        var orderNumber = await _ordersService.GenerateNumberAsync();
        order.Number = orderNumber.ToString();
    }
}
