#nullable enable
namespace Expertus.Creatio.Data.Entities;

[System.ComponentModel.DataAnnotations.Schema.Table("incoming_call_phone_numbers")]
public partial record IncomingCallPhoneNumber : BaseEntity
{
    public string Number { get; set; } = null!;
    public override string ToString() => Number;
}
#nullable disable
