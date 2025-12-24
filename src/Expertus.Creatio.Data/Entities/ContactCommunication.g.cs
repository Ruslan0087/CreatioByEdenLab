#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record ContactCommunication : BaseCommunication
{
    public Guid ContactId { get; set; }
    public bool IsCreatedBySynchronization { get; set; }
    public string? ExternalCommunicationType { get; set; }
    public bool BtcCreatedByContact { get; set; }
    public Contact? Contact { get; set; }

    public override string ToString() => Number;
}
#nullable disable
