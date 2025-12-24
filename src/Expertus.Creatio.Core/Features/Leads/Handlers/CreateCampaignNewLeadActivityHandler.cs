using Edenlab.Creatio.Abstractions;
using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.Exceptions;
using Expertus.Creatio.Core.Features.Leads.Commands;
using Expertus.Creatio.Data;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using Terrasoft.Core.Entities;

namespace Expertus.Creatio.Core.Features.Leads.Handlers;

public class CreateCampaignNewLeadActivityHandler : IRequestHandler<CreateCampaignNewLeadActivityCommand>
{
    private readonly IUserContext _userContext;
    private readonly IDateTimeService _dateTimeService;

    public CreateCampaignNewLeadActivityHandler(
        IUserContext userContext,
        IDateTimeService dateTimeService)
    {
        _userContext = userContext;
        _dateTimeService = dateTimeService;
    }

    public Task<Unit> Handle(CreateCampaignNewLeadActivityCommand request, CancellationToken cancellationToken)
    {
        var lead = FindSchema("Lead").CreateEntity(_userContext.Connection);
        lead.UseAdminRights = false;
        lead.FetchFromDB(request.LeadId);
        if (!lead.FetchFromDB(request.LeadId))
        {
            throw new EntityNotFoundException("Lead", request.LeadId);
        }

        var activity = FindSchema("Activity").CreateEntity(_userContext.Connection);
        activity.UseAdminRights = false;
        activity.SetDefColumnValues();

        activity.SetColumnValue("Title", ConstructActivityTitle(lead));
        activity.SetColumnValue("ShowInScheduler", true);
        activity.SetColumnValue("OwnerId", lead.GetColumnValue("OwnerId"));
        activity.SetColumnValue("RemindToOwner", true);
        activity.SetColumnValue("RemindToOwnerDate", _dateTimeService.UserTime);
        activity.SetColumnValue("ActivityCategoryId", DbConst.Activities.Categories.Call);
        activity.SetColumnValue("LeadId", lead.PrimaryColumnValue);
        activity.SetColumnValue("StartDate", _dateTimeService.UserTime);
        activity.SetColumnValue("DueDate", _dateTimeService.UserTime);
        activity.SetColumnValue("BtcMcferCampaignId", lead.GetColumnValue("BtcLeadCampaignId"));
        activity.SetColumnValue("ContactId", lead.GetColumnValue("QualifiedContactId"));
        activity.SetColumnValue("AccountId", lead.GetColumnValue("QualifiedAccountId"));
        activity.SetColumnValue("BtcActivityKindId", DbConst.Activities.Kinds.New);

        activity.Save(false);
        return Task.FromResult(Unit.Value);
    }

    private string ConstructActivityTitle(Entity lead)
    {
        var eventDate = lead.GetTypedColumnValue<DateTime>("BtcEventDate") != DateTime.MinValue
            ? lead.GetTypedColumnValue<DateTime>("BtcEventDate").ToString("dd.MM.yyyy")
            : null;
        return string.Join(
            "/",
            lead.GetTypedColumnValue<string>("BtcMarketingEventName"),
            lead.GetTypedColumnValue<string>("BtcProductServicePresentation"),
            eventDate,
            lead.GetTypedColumnValue<string>("QualifiedContactName"),
            lead.GetTypedColumnValue<string>("BtcLeadMainProductName"),
            lead.GetTypedColumnValue<string>("BtcProductVersionName"));
    }

    private EntitySchema FindSchema(string schemaName) =>
        _userContext.Connection.EntitySchemaManager.GetInstanceByName(schemaName);
}
