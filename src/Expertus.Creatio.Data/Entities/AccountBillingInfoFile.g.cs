#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record AccountBillingInfoFile : File
{
    public Guid? AccountBillingInfoId { get; set; }
    public AccountBillingInfo? AccountBillingInfo { get; set; }

    public override string ToString() => Name;
}
#nullable disable
