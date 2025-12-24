#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record PaymentType : BaseLookup
{
    public override string ToString() => Name;
}
#nullable disable
