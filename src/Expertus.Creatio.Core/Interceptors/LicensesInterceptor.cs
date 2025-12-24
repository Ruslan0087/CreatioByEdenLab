using Edenlab.Creatio.EntityFramework.ChangeTracking;
using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Core.Features.ContactDirections.Commands;
using Expertus.Creatio.Core.Features.Licenses.Commands;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class LicensesInterceptor : BaseEntityInterceptor<BtcLicenses>
{
    private readonly IMediator _mediator;
    private readonly IId3Service _id3Service;

    public LicensesInterceptor(
        IMediator mediator,
        IId3Service id3Service)
    {
        _mediator = mediator;
        _id3Service = id3Service;
    }

    public override async ValueTask AfterInsertAsync(BtcLicenses entity)
    {
        await SubscribeContactByUcdTypeAsync(entity);
    }

    public override async ValueTask AfterUpdateAsync(BtcLicenses entity, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        if (changedProperties.Any(x => x.Property.Name == nameof(BtcLicenses.BtcUcdContactId)))
        {
            await SubscribeContactByUcdTypeAsync(entity);
        }

        if (changedProperties.Any(x => x.Property.Name == nameof(BtcLicenses.BtcLookup1Id)) &&
            entity.BtcLookup1Id is not null)
        {
            await _id3Service.ChangeContactLicenseAsync(entity.Id, entity.BtcLookup1Id.Value);
        }

        await UpdateId3LicenseAsync(entity, changedProperties);
    }

    public override async ValueTask BeforeInsertAsync(BtcLicenses entity)
    {
        await GenerateCodeAsync(entity);
    }

    private async Task GenerateCodeAsync(BtcLicenses entity)
    {
        if (!string.IsNullOrEmpty(entity.BtcUcdNumber))
        {
            return;
        }

        var code = await _mediator.Send(new GenerateLicenseUcdNumberCommand());
        entity.BtcUcdNumber = code;
    }

    private async Task SubscribeContactByUcdTypeAsync(BtcLicenses entity)
    {
        if (entity.BtcUcdContactId is not null &&
            entity.BtcUcdTypeId is not null &&
            entity.BtcUcdProductId is not null)
        {
            await _mediator.Send(new SubscribeContactByUcdTypeCommand(
                entity.BtcUcdContactId.Value,
                entity.BtcUcdTypeId.Value,
                entity.BtcUcdProductId.Value));
        }
    }

    private async Task UpdateId3LicenseAsync(BtcLicenses entity, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        if (changedProperties.Any(x =>
            x.Property.Name is
                nameof(BtcLicenses.BtcUcdTypeId) or
                nameof(BtcLicenses.BtcUcdProductId) or
                nameof(BtcLicenses.BtcUcdStartDate) or
                nameof(BtcLicenses.BtcFinshDate)) &&
            (entity.BtcUcdTypeId != DbConst.Licenses.Types.Gift || entity.BtcSendedInID3))
        {
            await _id3Service.UpdateLicenseAsync(entity.Id);
        }
    }
}
