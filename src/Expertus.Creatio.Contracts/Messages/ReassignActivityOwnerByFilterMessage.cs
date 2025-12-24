namespace Expertus.Creatio.Contracts.Messages;

public class ReassignActivityOwnerByFilterMessage
{
    public string Filter { get; set; } = null!;
    public Guid NewOwnerId { get; set; }
    public DateTime NewDate { get; set; }
}
