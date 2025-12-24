#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record EdlEsputnikAccountDirection : BaseEntity, ISoftDeleteEntity
{
    public Guid? EsputnikAccountId { get; set; }
    public Guid DirectionId { get; set; }
    public bool RecordInactive { get; set; }
    public EdlEsputnikAccount? EsputnikAccount { get; set; }
    public BtcGoods? Direction { get; set; }
}
#nullable disable
