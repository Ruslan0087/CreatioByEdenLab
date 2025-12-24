#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record SysModuleReport : BaseEntity
{
    public string Caption { get; set; } = null!;
    public Guid? SysModuleId { get; set; }
    public bool AutoPreview { get; set; }
    public string? HelpContextId { get; set; }
    public string? MacrosList { get; set; }
    public Guid TypeId { get; set; }
    public byte[]? File { get; set; }
    public string? FileName { get; set; }
    public Guid? SysReportSchemaUId { get; set; }
    public Guid? SysOptionsPageSchemaUId { get; set; }
    public bool ShowInSection { get; set; }
    public bool ShowInCard { get; set; }
    public bool ConvertInPDF { get; set; }
    public Guid? TypeColumnValue { get; set; }
    public string? MacrosSettings { get; set; }
    public Guid? SysEntitySchemaId { get; set; }
    public SysModule? SysModule { get; set; }
    public SysModuleReportType? Type { get; set; }
    public VwEntityObjects? SysEntitySchema { get; set; }

    public override string ToString() => Caption;
}
#nullable disable
