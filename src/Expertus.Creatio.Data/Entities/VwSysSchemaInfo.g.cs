#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record VwSysSchemaInfo : VwSysSchemaInWorkspace
{
    public override string ToString() => Caption!;
}
#nullable disable
