#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record Country : BaseImageLookup
{
    public string? BillingInfo { get; set; }
    public Guid? TimeZoneId { get; set; }
    public string? Code { get; set; }
    public string? Alpha2Code { get; set; }
    public TimeZone? TimeZone { get; set; }

    public override string ToString() => Name;
}
#nullable disable
