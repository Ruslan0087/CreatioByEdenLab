namespace Expertus.Creatio.Data.Entities;

public partial record SysAdminUnit
{
    public ICollection<SysUserInRole> SysUserInRoles { get; set; } = null!;
}
