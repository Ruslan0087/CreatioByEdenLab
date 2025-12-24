using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.EntityFramework.ChangeTracking;
using Edenlab.Creatio.EntityFramework.Interception;
using Edenlab.Creatio.MessageBus;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Contracts.Messages.Contracts;
using Expertus.Creatio.Core.Features.ContactDirections.Commands;
using Expertus.Creatio.Core.Features.Contracts.Commands;
using Expertus.Creatio.Core.Features.OrderProducts.Queries;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class OrderProductsInterceptor : BaseEntityInterceptor<OrderProduct>
{
    private readonly IMediator _mediator;
    private readonly ICreatioBus _creatioBus;
    private readonly IDbContext _dbContext;
    private readonly ILocalizationStorage _localizationStorage;
    private readonly ILogger<OrderProductsInterceptor> _logger;

    public OrderProductsInterceptor(
        IMediator mediator,
        ICreatioBus creatioBus,
        IDbContext dbContext,
        ILocalizationStorage localizationStorage,
        ILogger<OrderProductsInterceptor> logger)
    {
        _mediator = mediator;
        _creatioBus = creatioBus;
        _dbContext = dbContext;
        _localizationStorage = localizationStorage;
        _logger = logger;
    }

    public override async ValueTask BeforeInsertAsync(OrderProduct entity)
    {
        if (entity.ProductId is not null && entity.BtcContactId is not null)
        {
            await _mediator.Send(new SubscribeContactByOrderProductCommand(entity.BtcContactId.Value, entity.ProductId.Value));
        }

        await SetNumberAsync(entity);

        if (entity.BtcDateStart is not null)
        {
            await SetEndDateAsync(entity);
        }

        await SetContactEmailAsync(entity);
    }

    public override ValueTask BeforeDeleteAsync(OrderProduct entity)
    {
        if (entity.BtcUKDWithLinkId is not null)
        {
            throw new ValidationException(_localizationStorage.Get("validation.orders.products.delete_with_ukd"));
        }

        return default;
    }

    public override async ValueTask AfterDeleteAsync(OrderProduct entity)
    {
        await CancelOrderProductContractAsync(entity.ContractId);
    }

    public override async ValueTask AfterUpdateAsync(OrderProduct entity, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        await SyncContractsAsync(entity, changedProperties);
    }

    private async Task CancelOrderProductContractAsync(Guid? contractId)
    {
        if (contractId is null)
        {
            return;
        }

        await _mediator.Send(new CancelOrderProductContractCommand(contractId.Value));
    }

    private async Task SyncContractsAsync(
        OrderProduct entity,
        IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        if (!changedProperties.Any(x => x.Property.Name.In("BtcReceiverId", "BtcReceiver2Id")))
        {
            return;
        }

        await _creatioBus.Publish(new MergeContractsFromOrderMessage(entity.OrderId!.Value));
    }

    private async Task SetEndDateAsync(OrderProduct entity)
    {
        try
        {
            var result = await _mediator.Send(new CalculateOrderProductEndDateQuery
            {
                Interval = entity.BtcInterval,
                LotId = entity.BtcLotId,
                OrderId = entity.OrderId!.Value,
                ProductId = entity.ProductId,
                StartDate = entity.BtcDateStart!.Value
            });
            entity.BtcDateFinish = result;
        }
        catch (Exception e)
        {
            _logger.LogWarning(
                e,
                "Error during calculation end date of order product {Id}",
                entity.Id);
        }
    }

    private async Task SetNumberAsync(OrderProduct entity)
    {
        if (entity.OrderId is null)
        {
            return;
        }

        var orderProductsCount = await _dbContext.OrderProducts.CountAsync(x => x.OrderId == entity.OrderId);
        entity.SetNumber(orderProductsCount + 1);
    }

    private async Task SetContactEmailAsync(OrderProduct orderProduct)
    {
        if (orderProduct.BtcContactEmailLookId is not null || orderProduct.BtcContactId is null)
        {
            return;
        }

        var emailCommunication = await _dbContext.ContactCommunications
            .Where(x => x.ContactId == orderProduct.BtcContactId &&
                x.CommunicationTypeId == DbConst.Communication.Types.PrimaryEmail)
            .Select(x => new ContactCommunication
            {
                Id = x.Id,
                Number = x.Number
            })
            .FirstOrDefaultAsync();
        if (emailCommunication is null)
        {
            return;
        }

        orderProduct.BtcContactEmailLookId = emailCommunication.Id;
        orderProduct.BtcContactEmail = emailCommunication.Number;
    }
}
