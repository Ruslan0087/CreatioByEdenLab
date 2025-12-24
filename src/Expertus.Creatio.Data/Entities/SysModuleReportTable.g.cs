#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record SysModuleReportTable : BaseEntity
{
    public string? Name { get; set; }
    public string? MacrosList { get; set; }
    public Guid? SysModuleReportId { get; set; }
    public string? ReferenceColumn { get; set; }
    public string Caption { get; set; } = null!;
    public byte[]? Filter { get; set; }
    public Guid? ObjectId { get; set; }
    public string? ObjectColumnPath { get; set; }
    public string? ObjectColumnCaption { get; set; }
    public string? ReferenceColumnCaption { get; set; }
    public bool IsEmptyTableHide { get; set; }
    public string? FilterSettings { get; set; }
    public string? MacrosSettings { get; set; }
    public SysModuleReport? SysModuleReport { get; set; }

    public override string ToString() => Name!;
}
#nullable disable
