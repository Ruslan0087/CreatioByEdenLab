namespace Expertus.Creatio.Contracts.Configuration.Activities;

public class ActivityReassignOwnerFilterRequest
{
    public string Filter { get; set; } = null!;
    public Guid NewOwnerId { get; set; }
    public DateTime? NewDate { get; set; }
}
