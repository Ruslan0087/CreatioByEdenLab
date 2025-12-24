#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record SysSettings : BaseCodeLookup
{
    public string? ValueTypeName { get; set; }
    public Guid? SysFolderId { get; set; }
    public bool IsPersonal { get; set; }
    public bool IsCacheable { get; set; }
    public Guid? ReferenceSchemaUId { get; set; }
    public bool IsSSPAvailable { get; set; }
    public SysSettingsFolder? SysFolder { get; set; }

    public override string ToString() => Name;
}
#nullable disable
