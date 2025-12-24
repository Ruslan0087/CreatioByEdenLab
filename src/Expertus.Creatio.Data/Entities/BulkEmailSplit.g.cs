#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BulkEmailSplit : BaseEntity
{
    public string Name { get; set; } = null!;
    public Guid? OwnerId { get; set; }
    public Guid? StatusId { get; set; }
    public decimal RecipientPercent { get; set; }
    public DateTime? StartDate { get; set; }
    public bool StartManual { get; set; }
    public int RecipientCount { get; set; }
    public Guid? SegmentsStatusId { get; set; }
    public string? Notes { get; set; }
    public string? TransferTableName { get; set; }
    public int TestRecipientCount { get; set; }
    public Contact? Owner { get; set; }
    public BulkEmailSplitStatus? Status { get; set; }
    public SegmentStatus? SegmentsStatus { get; set; }

    public override string ToString() => Name;
}
#nullable disable
