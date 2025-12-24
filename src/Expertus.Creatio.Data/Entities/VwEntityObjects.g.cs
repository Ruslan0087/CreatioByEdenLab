#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record VwEntityObjects : BaseEntity
{
    public string? Name { get; set; }
    public string? Title { get; set; }
    public override string ToString() => Title!;
}
#nullable disable
