#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record SysRepository : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;
    public bool IsActive { get; set; }
    public override string ToString() => Name;
}
#nullable disable
