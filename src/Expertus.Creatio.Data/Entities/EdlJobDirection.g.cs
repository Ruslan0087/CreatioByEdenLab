#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record EdlJobDirection : BaseEntity
{
    public Guid? JobId { get; set; }
    public Guid? DirectionId { get; set; }
    public Job? Job { get; set; }
    public BtcGoods? Direction { get; set; }
}
#nullable disable
