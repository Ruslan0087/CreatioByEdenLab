#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record Case : BaseCase
{
    public Guid? ParentCaseId { get; set; }
    public Guid? ParentActivityId { get; set; }
    public Guid? BtcOrderId { get; set; }
    public Guid? BtcRefusalReasonId { get; set; }
    public Guid ServiceItemId { get; set; }
    public Guid? ProcessingTimeUnitId { get; set; }
    public int ProcessingTimeUnitValue { get; set; }
    public bool BtcContractPertPayment { get; set; }
    public bool BtcIsDebitory { get; set; }
    public bool BtcBadDebt { get; set; }
    public Guid? ServicePactId { get; set; }
    public Guid? ServiceCategoryId { get; set; }
    public Guid? SolvedOnSupportLevelId { get; set; }
    public Guid? SupportLevelId { get; set; }
    public Guid? HolderId { get; set; }
    public Case? ParentCase { get; set; }
    public Activity? ParentActivity { get; set; }
    public Order? BtcOrder { get; set; }
    public BtcRefusalReasonLookup? BtcRefusalReason { get; set; }
    public ServiceItem? ServiceItem { get; set; }
    public TimeUnit? ProcessingTimeUnit { get; set; }
    public ServicePact? ServicePact { get; set; }
    public ServiceCategory? ServiceCategory { get; set; }
    public RoleInServiceTeam? SolvedOnSupportLevel { get; set; }
    public RoleInServiceTeam? SupportLevel { get; set; }
    public Contact? Holder { get; set; }

    public override string ToString() => Number!;
}
#nullable disable
