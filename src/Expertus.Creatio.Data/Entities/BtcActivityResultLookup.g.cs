#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcActivityResultLookup : BaseLookup
{
    public Guid? BtcActivityResultTypeId { get; set; }
    public BtcActivityResultTypeLookup? BtcActivityResultType { get; set; }

    public override string ToString() => Name;
}
#nullable disable
