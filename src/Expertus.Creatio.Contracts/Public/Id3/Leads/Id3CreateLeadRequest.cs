using System;
using System.Text.Json.Serialization;

namespace Expertus.Creatio.Contracts.Public.Id3.Leads;

public class Id3CreateLeadRequest
{
    [JsonPropertyName("BtcBitrixId")]
    public string? BtcBitrixId { get; set; }

    [JsonPropertyName("BtcSiteId")]
    public string? BtcSiteId { get; set; }

    [JsonPropertyName("BtcCampaniaEventId")]
    public string? BtcCampaniaEventId { get; set; }

    [JsonPropertyName("BtcEventDate")]
    public DateTime? BtcEventDate { get; set; }

    [JsonPropertyName("BpmRef")]
    public string? BpmRef { get; set; }

    [JsonPropertyName("LeadTypeId")]
    public Guid? LeadTypeId { get; set; }

    [JsonPropertyName("BtcMainProductCode")]
    public string? BtcMainProductCode { get; set; }

    [JsonPropertyName("BtcProductVersionCode")]
    public string? BtcProductVersionCode { get; set; }

    [JsonPropertyName("BtcJobId3")]
    public string? BtcJobId3 { get; set; }

    [JsonPropertyName("BtcJobTitle")]
    public string? BtcJobTitle { get; set; }

    [JsonPropertyName("UtmSourceStr")]
    public string? UtmSourceStr { get; set; }

    [JsonPropertyName("UtmMediumStr")]
    public string? UtmMediumStr { get; set; }

    [JsonPropertyName("UtmCampaignStr")]
    public string? UtmCampaignStr { get; set; }

    [JsonPropertyName("UtmContentStr")]
    public string? UtmContentStr { get; set; }

    [JsonPropertyName("BtcLeadUtmTerm")]
    public string? BtcLeadUtmTerm { get; set; }

    [JsonPropertyName("BtcProductService")]
    public string? BtcProductService { get; set; }
}
