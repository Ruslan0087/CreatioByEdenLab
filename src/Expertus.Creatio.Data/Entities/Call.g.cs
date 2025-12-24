#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record Call : BaseEntity
{
    public string? IntegrationId { get; set; }
    public string? ParentCallId { get; set; }
    public string? CallerId { get; set; }
    public string? CalledId { get; set; }
    public string? RedirectingId { get; set; }
    public string? RedirectionId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int Duration { get; set; }
    public int BeforeConnectionTime { get; set; }
    public int TalkTime { get; set; }
    public int HoldTime { get; set; }
    public Guid? DirectionId { get; set; }
    public string? Caption { get; set; }
    public Guid? ContactId { get; set; }
    public Guid? AccountId { get; set; }
    public Guid? ResultId { get; set; }
    public string? Comment { get; set; }
    public string? Notes { get; set; }
    public Guid? ActivityId { get; set; }
    public Guid? OrderId { get; set; }
    public Guid? LeadId { get; set; }
    public string? GloballyUniqueCallLinkageId { get; set; }
    public Guid? BtcReasonForContactId { get; set; }
    public Guid? BtcCategoryOfContactId { get; set; }
    public Guid? CaseId { get; set; }
    public string? EdlCallCenterNumber { get; set; }
    public CallDirection? Direction { get; set; }
    public Contact? Contact { get; set; }
    public Account? Account { get; set; }
    public ActivityResult? Result { get; set; }
    public Activity? Activity { get; set; }
    public Order? Order { get; set; }
    public Lead? Lead { get; set; }
    public BtcReasonForContactLookup? BtcReasonForContact { get; set; }
    public BtcCategoryOfContactLookup? BtcCategoryOfContact { get; set; }
    public Case? Case { get; set; }

    public override string ToString() => Caption!;
}
#nullable disable
