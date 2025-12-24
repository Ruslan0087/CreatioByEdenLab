#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BulkEmail : BaseEntity
{
    public string Name { get; set; } = null!;
    public Guid OwnerId { get; set; }
    public Guid TypeId { get; set; }
    public Guid StatusId { get; set; }
    public DateTime? StartDate { get; set; }
    public string? SenderName { get; set; }
    public string? SenderEmail { get; set; }
    public DateTime? SendStartDate { get; set; }
    public DateTime? SendDueDate { get; set; }
    public decimal Clicks { get; set; }
    public decimal Opens { get; set; }
    public decimal SoftBounce { get; set; }
    public decimal HardBounce { get; set; }
    public decimal Unsubscribe { get; set; }
    public decimal Spam { get; set; }
    public int ClicksCount { get; set; }
    public int OpensCount { get; set; }
    public int SoftBounceCount { get; set; }
    public int HardBounceCount { get; set; }
    public int UnsubscribeCount { get; set; }
    public int SpamCount { get; set; }
    public int RecipientCount { get; set; }
    public DateTime? LastActualizeDate { get; set; }
    public string? TemplateSubject { get; set; }
    public string? TemplateBody { get; set; }
    public int DeliveredCount { get; set; }
    public int NotDeliveredCount { get; set; }
    public int InQueueCount { get; set; }
    public int CanceledCount { get; set; }
    public int BlankEmailCount { get; set; }
    public int IncorrectEmailCount { get; set; }
    public int UnreachableEmailCount { get; set; }
    public int DoNotUseEmailCount { get; set; }
    public int UnsubscribedByTypeCount { get; set; }
    public int DuplicateEmailCount { get; set; }
    public int RejectedCount { get; set; }
    public int CommonErrorCount { get; set; }
    public int InvalidAddresseeCount { get; set; }
    public decimal PercentWeight { get; set; }
    public decimal PercentActiveWeight { get; set; }
    public decimal PercentInactiveWeight { get; set; }
    public int SendCount { get; set; }
    public int CommunicationLimitCount { get; set; }
    public string? UtmSource { get; set; }
    public string? UtmMedium { get; set; }
    public string? UtmCampaign { get; set; }
    public string? UtmTerm { get; set; }
    public string? UtmContent { get; set; }
    public string? Domains { get; set; }
    public bool UseUtm { get; set; }
    public DateTime? StatisticDate { get; set; }
    public bool ResponseProcessingCompleted { get; set; }
    public Guid CategoryId { get; set; }
    public Guid? LaunchOptionId { get; set; }
    public string? TemplateConfig { get; set; }
    public int DeliveryError { get; set; }
    public bool IsSystemEmail { get; set; }
    public int TemplateNotFoundCount { get; set; }
    public int SendersDomainNotVerifiedCount { get; set; }
    public int SendersNameNotValidCount { get; set; }
    public Guid? AudienceSchemaId { get; set; }
    public bool IsAudienceInited { get; set; }
    public Guid ThrottlingModeId { get; set; }
    public Guid PriorityId { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public DateTime BusinessTimeEnd { get; set; }
    public DateTime BusinessTimeStart { get; set; }
    public string? DeliveryScheduleDays { get; set; }
    public Guid DeliveryScheduleId { get; set; }
    public Guid? ThrottlingQueueId { get; set; }
    public int ExpiredCount { get; set; }
    public Guid TimeZoneId { get; set; }
    public int StoppedSummaryCount { get; set; }
    public int StoppedManuallyCount { get; set; }
    public int StoppedInProviderCount { get; set; }
    public int ExpiredSummaryCount { get; set; }
    public int ExpiredInProviderCount { get; set; }
    public int DelayBetweenEmail { get; set; }
    public int DailyLimit { get; set; }
    public string? ProviderName { get; set; }
    public string? Notes { get; set; }
    public Guid? CampaignId { get; set; }
    public Guid? SplitTestId { get; set; }
    public Guid? SegmentsStatusId { get; set; }
    public Contact? Owner { get; set; }
    public BulkEmailType? Type { get; set; }
    public BulkEmailStatus? Status { get; set; }
    public BulkEmailCategory? Category { get; set; }
    public BulkEmailLaunchOption? LaunchOption { get; set; }
    public BulkEmailAudienceSchema? AudienceSchema { get; set; }
    public BulkEmailThrottlingMode? ThrottlingMode { get; set; }
    public BulkEmailPriority? Priority { get; set; }
    public EmailDeliverySchedule? DeliverySchedule { get; set; }
    public EmailThrottlingQueue? ThrottlingQueue { get; set; }
    public TimeZone? TimeZone { get; set; }
    public Campaign? Campaign { get; set; }
    public BulkEmailSplit? SplitTest { get; set; }
    public SegmentStatus? SegmentsStatus { get; set; }

    public override string ToString() => Name;
}
#nullable disable
