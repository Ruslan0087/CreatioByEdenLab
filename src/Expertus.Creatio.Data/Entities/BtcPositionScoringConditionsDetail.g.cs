#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcPositionScoringConditionsDetail : BaseEntity
{
    public string? BtcName { get; set; }
    public Guid BtcBtcprioritiesId { get; set; }
    public Guid? BtcTitleId { get; set; }
    public Guid? BtcMainProductId { get; set; }
    public int BtcTitleCoefficient { get; set; }
    public Btcpriorities? BtcBtcpriorities { get; set; }
    public Job? BtcTitle { get; set; }
    public Product? BtcMainProduct { get; set; }

    public override string ToString() => BtcName!;
}
#nullable disable
