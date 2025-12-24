#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcCategoryOfContactLookup : BaseLookup
{
    public Guid? BtcCallDirectionId { get; set; }
    public CallDirection? BtcCallDirection { get; set; }

    public override string ToString() => Name;
}
#nullable disable
