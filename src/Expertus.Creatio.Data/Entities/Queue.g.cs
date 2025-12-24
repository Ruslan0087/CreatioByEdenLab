#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record Queue : BaseEntity
{
    public string Name { get; set; } = null!;
    public Guid? EntitySchemaUId { get; set; }
    public Guid? PriorityId { get; set; }
    public Guid StatusId { get; set; }
    public Guid? ProcessSchemaUId { get; set; }
    public string? EntitySchemaCaption { get; set; }
    public string? ProcessSchemaCaption { get; set; }
    public string? FilterData { get; set; }
    public string? FilterEditData { get; set; }
    public bool IsManuallyFilling { get; set; }
    public Guid QueueEntitySchemaId { get; set; }
    public Guid BusinessProcessSchemaId { get; set; }
    public Guid? QueueUpdateFrequencyId { get; set; }
    public QueuePriority? Priority { get; set; }
    public QueueStatus? Status { get; set; }
    public VwQueueSysSchema? QueueEntitySchema { get; set; }
    public VwQueueSysProcess? BusinessProcessSchema { get; set; }
    public QueueUpdateFrequency? QueueUpdateFrequency { get; set; }

    public override string ToString() => Name;
}
#nullable disable
