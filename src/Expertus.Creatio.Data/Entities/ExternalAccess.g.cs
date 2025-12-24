#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record ExternalAccess : BaseEntity
{
    public string AccessReason { get; set; } = null!;
    public string? Notes { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime DueDate { get; set; }
    public Guid? GrantorId { get; set; }
    public bool IsActive { get; set; }
    public bool IsDataIsolationEnabled { get; set; }
    public bool IsSystemOperationsRestricted { get; set; }
    public Guid ExternalAccessClientId { get; set; }
    public Contact? Grantor { get; set; }
    public ExternalAccessClient? ExternalAccessClient { get; set; }

    public override string ToString() => AccessReason;
}
#nullable disable
