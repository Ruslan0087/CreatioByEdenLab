#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record OmniChat : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
    public Guid? StatusId { get; set; }
    public DateTime? CloseDate { get; set; }
    public string? ChatPreview { get; set; }
    public string? Conversation { get; set; }
    public Guid? ContactId { get; set; }
    public Guid? ChannelId { get; set; }
    public Guid? OperatorId { get; set; }
    public int UnprocessedMsgCount { get; set; }
    public DateTime? ChatStartDate { get; set; }
    public DateTime? ChatEndDate { get; set; }
    public int FirstReplyTime { get; set; }
    public DateTime? AcceptDate { get; set; }
    public Guid? DirectedOperatorId { get; set; }
    public int ChatDuration { get; set; }
    public DateTime? CompletionDate { get; set; }
    public Guid? ParentId { get; set; }
    public Guid? LeadId { get; set; }
    public int LastMessageDirection { get; set; }
    public Guid QueueId { get; set; }
    public Guid? CaseId { get; set; }
    public OmnichannelChatStatus? Status { get; set; }
    public Contact? Contact { get; set; }
    public Channel? Channel { get; set; }
    public SysAdminUnit? Operator { get; set; }
    public SysAdminUnit? DirectedOperator { get; set; }
    public OmniChat? Parent { get; set; }
    public Lead? Lead { get; set; }
    public ChatQueue? Queue { get; set; }
    public Case? Case { get; set; }

    public override string ToString() => Name;
}
#nullable disable
