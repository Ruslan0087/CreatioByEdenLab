#nullable enable
namespace Expertus.Creatio.Data.Entities;

[System.ComponentModel.DataAnnotations.Schema.Table("incoming_call_phone_number_lead_types")]
public partial record IncomingCallPhoneNumberLeadType : BaseEntity
{
    public Guid? LeadTypeId { get; set; }
    public Guid NumberId { get; set; }
    public LeadType? LeadType { get; set; }
    public IncomingCallPhoneNumber? Number { get; set; }
}
#nullable disable
