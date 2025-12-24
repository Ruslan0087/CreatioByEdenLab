#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record SysFile : File
{
    public string? RecordSchemaName { get; set; }
    public Guid? RecordId { get; set; }
    public bool ToDelete { get; set; }
    public string? LastError { get; set; }
    public override string ToString() => Name;
}
#nullable disable
