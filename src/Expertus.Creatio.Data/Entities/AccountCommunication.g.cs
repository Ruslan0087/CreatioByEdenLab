#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record AccountCommunication : BaseCommunication
{
    public Guid? AccountId { get; set; }
    public Account? Account { get; set; }

    public override string ToString() => Number;
}
#nullable disable
