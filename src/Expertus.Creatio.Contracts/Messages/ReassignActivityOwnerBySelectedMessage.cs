namespace Expertus.Creatio.Contracts.Messages;

public class ReassignActivityOwnerBySelectedMessage
{
    public Guid[] SelectedIds { get; set; } = null!;
    public Guid NewOwnerId { get; set; }
    public DateTime NewDate { get; set; }
}
