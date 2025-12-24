#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record QueueItem : BaseEntity
{
    public Guid QueueId { get; set; }
    public Guid? EntityRecordId { get; set; }
    public Guid? SysProcessDataId { get; set; }
    public Guid? StatusId { get; set; }
    public Guid? OperatorId { get; set; }
    public DateTime? NextProcessingDate { get; set; }
    public int PostponesCount { get; set; }
    public int NextProcessingDateOrder { get; set; }
    public string? Caption { get; set; }
    public Queue? Queue { get; set; }
    public QueueItemStatus? Status { get; set; }
    public Contact? Operator { get; set; }

    public override string ToString() => Caption!;
}
#nullable disable
