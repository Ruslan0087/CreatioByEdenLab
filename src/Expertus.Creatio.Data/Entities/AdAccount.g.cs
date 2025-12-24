#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record AdAccount : BaseEntity
{
    public string? AccountId { get; set; }
    public Guid? ConnectionStatusId { get; set; }
    public Guid? AdPlatformId { get; set; }
    public string? AdAccountUrl { get; set; }
    public string? Name { get; set; }
    public AdAccountConnectionState? ConnectionStatus { get; set; }
    public AdPlatform? AdPlatform { get; set; }

    public override string ToString() => Name!;
}
#nullable disable
