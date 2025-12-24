#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record LandingType : BaseLookup
{
    public Guid SchemaUidId { get; set; }
    public VwSysSchemaInfo? SchemaUid { get; set; }

    public override string ToString() => Name;
}
#nullable disable
