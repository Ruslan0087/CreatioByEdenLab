#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record QualifyStatus : BaseLookup
{
    public int StageNumber { get; set; }
    public string? Color { get; set; }
    public bool IsDisplayed { get; set; }
    public int StageOrder { get; set; }
    public int StageInnerOrder { get; set; }
    public bool IsFinal { get; set; }
    public bool Successful { get; set; }
    public override string ToString() => Name;
}
#nullable disable
