using Edenlab.Creatio.EventSourcing;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using System;

namespace Expertus.Creatio.Core.Events.Leads;

public class Id3LeadReceived : IEvent
{
    public Guid EventId { get; set; } = Guid.NewGuid();
    public string? BtcBitrixId { get; set; }
    public string? BtcSiteId { get; set; }
    public string? BtcCampaniaEventId { get; set; }
    public DateTime? BtcEventDate { get; set; }
    public string? BpmRef { get; set; }
    public Guid? LeadTypeId { get; set; }
    public string? BtcMainProductCode { get; set; }
    public string? BtcProductVersionCode { get; set; }
    public string? BtcJobId3 { get; set; }
    public string? BtcJobTitle { get; set; }
    public string? UtmSourceStr { get; set; }
    public string? UtmMediumStr { get; set; }
    public string? UtmCampaignStr { get; set; }
    public string? UtmContentStr { get; set; }
    public string? BtcLeadUtmTerm { get; set; }
    public string? BtcProductService { get; set; }

    public Lead CreateLead()
    {
        return new Lead
        {
            Id = EventId,
            BtcBitrixId = int.TryParse(BtcBitrixId, out var bId) ? bId : 0,
            BtcSiteId = BtcSiteId,
            BtcCampaniaEventId = BtcCampaniaEventId,
            BtcEventDate = BtcEventDate,
            BpmRef = BpmRef,
            LeadTypeId = LeadTypeId,
            BtcMainProductCode = BtcMainProductCode,
            BtcProductVersionCode = BtcProductVersionCode,
            BtcJobId3 = BtcJobId3,
            BtcJobTitle = BtcJobTitle,
            UtmSourceStr = UtmSourceStr,
            UtmMediumStr = UtmMediumStr,
            UtmCampaignStr = UtmCampaignStr,
            UtmContentStr = UtmContentStr,
            BtcLeadUtmTerm = BtcLeadUtmTerm,
            BtcProductService = BtcProductService,
            LeadTypeStatusId = DbConst.Leads.Types.Statuses.Discovered,
            LeadTypeDetailsId = DbConst.Leads.Types.Details.PQL,
            RegisterMethodId = DbConst.Leads.RegisteredMethod.AddedManually,
            StatusId = DbConst.Leads.Statuses.New,
            ShowDistributionPage = true
        };
    }
}
