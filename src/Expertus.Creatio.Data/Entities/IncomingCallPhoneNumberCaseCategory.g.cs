#nullable enable
namespace Expertus.Creatio.Data.Entities;

[System.ComponentModel.DataAnnotations.Schema.Table("incoming_call_phone_number_case_categories")]
public partial record IncomingCallPhoneNumberCaseCategory : BaseEntity
{
    public Guid NumberId { get; set; }
    public Guid CaseCategoryId { get; set; }
    public IncomingCallPhoneNumber? Number { get; set; }
    public CaseCategory? CaseCategory { get; set; }
}
#nullable disable
