#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcProductPromoType : BaseLookup
{
    public Guid? BtcOrderTypeId { get; set; }
    public BtcPriceType? BtcOrderType { get; set; }

    public override string ToString() => Name;
}
#nullable disable
