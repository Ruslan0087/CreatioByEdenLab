#nullable enable
namespace Expertus.Creatio.Data.Entities;

[System.ComponentModel.DataAnnotations.Schema.Table("incoming_call_phone_number_campaigns")]
public partial record IncomingCallPhoneNumberCampaign : BaseEntity
{
    public Guid CampaignId { get; set; }
    public Guid NumberId { get; set; }
    public BtcMcferCampaign? Campaign { get; set; }
    public IncomingCallPhoneNumber? Number { get; set; }
}
#nullable disable
