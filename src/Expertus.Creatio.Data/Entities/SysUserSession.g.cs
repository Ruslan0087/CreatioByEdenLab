#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record SysUserSession : BaseEntity
{
    public Guid? SysUserId { get; set; }
    public string SessionId { get; set; } = null!;
    public DateTime SessionStartDate { get; set; }
    public DateTime? SessionEndDate { get; set; }
    public int SessionEndMethod { get; set; }
    public string? ClientIP { get; set; }
    public string? Agent { get; set; }
    public Guid? ExternalAccessId { get; set; }
    public SysAdminUnit? SysUser { get; set; }
    public ExternalAccess? ExternalAccess { get; set; }
}
#nullable disable
