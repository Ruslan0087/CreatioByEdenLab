#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record CaseStatus : BaseLookup
{
    public bool IsFinal { get; set; }
    public bool IsResolved { get; set; }
    public bool IsPaused { get; set; }
    public string? ButtonCaption { get; set; }
    public Guid? ClosureCodeId { get; set; }
    public bool IsCloseOnSave { get; set; }
    public Guid? ImageId { get; set; }
    public string? Color { get; set; }
    public bool IsDisplayed { get; set; }
    public int StageNumber { get; set; }
    public ClosureCode? ClosureCode { get; set; }
    public SysImage? Image { get; set; }

    public override string ToString() => Name;
}
#nullable disable
