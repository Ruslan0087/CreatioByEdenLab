#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BaseCommunication : BaseEntity
{
    public Guid CommunicationTypeId { get; set; }
    public string Number { get; set; } = null!;
    public int Position { get; set; }
    public string? SocialMediaId { get; set; }
    public string? SearchNumber { get; set; }
    public bool Primary { get; set; }
    public bool NonActual { get; set; }
    public Guid? NonActualReasonId { get; set; }
    public DateTime? DateSetNonActual { get; set; }
    public CommunicationType? CommunicationType { get; set; }
    public NonActualReason? NonActualReason { get; set; }

    public override string ToString() => Number;
}
#nullable disable
