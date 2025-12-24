#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcReasonForContactLookup : BaseLookup
{
    public Guid? BtcBtcCategoryOfContactId { get; set; }
    public BtcCategoryOfContactLookup? BtcBtcCategoryOfContact { get; set; }

    public override string ToString() => Name;
}
#nullable disable
