#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record ExternalAccessClient : BaseEntity
{
    public string ClientId { get; set; } = null!;
    public override string ToString() => ClientId;
}
#nullable disable
