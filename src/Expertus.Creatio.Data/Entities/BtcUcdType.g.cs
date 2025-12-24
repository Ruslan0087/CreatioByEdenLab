#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcUcdType : BaseLookup
{
    public bool IsSubscribedToEmailNewsletter { get; set; }
    public override string ToString() => Name;
}
#nullable disable
