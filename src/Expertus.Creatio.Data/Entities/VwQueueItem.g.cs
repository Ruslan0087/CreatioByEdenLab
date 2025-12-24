#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record VwQueueItem : QueueItem
{
    public Guid? ContactId { get; set; }
    public Guid? AccountId { get; set; }
    public Guid? CaseId { get; set; }
    public Guid? LastActivityId { get; set; }
    public Guid? OrderId { get; set; }
    public Contact? Contact { get; set; }
    public Account? Account { get; set; }
    public Case? Case { get; set; }
    public Activity? LastActivity { get; set; }
    public Order? Order { get; set; }

    public override string ToString() => Caption!;
}
#nullable disable
