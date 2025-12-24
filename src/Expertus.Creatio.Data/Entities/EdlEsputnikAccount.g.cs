#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record EdlEsputnikAccount : BaseLookup, ISoftDeleteEntity
{
    public string ApiKey { get; set; } = null!;
    public string Login { get; set; } = null!;
    public bool RecordInactive { get; set; }
    public override string ToString() => Name;
}
#nullable disable
