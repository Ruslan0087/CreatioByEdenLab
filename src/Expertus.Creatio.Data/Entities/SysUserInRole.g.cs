#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record SysUserInRole : BaseEntity
{
    public Guid? SysUserId { get; set; }
    public Guid? SysRoleId { get; set; }
    public SysAdminUnit? SysUser { get; set; }
    public SysAdminUnit? SysRole { get; set; }
}
#nullable disable
