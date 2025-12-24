#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcProductScoringConditionsDetail : BaseEntity
{
    public string? BtcName { get; set; }
    public Guid BtcBtcprioritiesId { get; set; }
    public Guid? BtcMainProductId { get; set; }
    public int BtcProductCoefficient { get; set; }
    public Guid? BtcCampaniaTypeId { get; set; }
    public Guid? BtcProductsPriorityLeadId { get; set; }
    public Guid? BtcLeadTypeId { get; set; }
    public Btcpriorities? BtcBtcpriorities { get; set; }
    public Product? BtcMainProduct { get; set; }
    public BtcCampaniaTypeLook? BtcCampaniaType { get; set; }
    public BtcProductsPriorityLeadLookup? BtcProductsPriorityLead { get; set; }
    public LeadType? BtcLeadType { get; set; }

    public override string ToString() => BtcName!;
}
#nullable disable
