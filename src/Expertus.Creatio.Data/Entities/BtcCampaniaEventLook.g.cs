#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcCampaniaEventLook : BaseLookup
{
    public string? BtcCampaniaEventId { get; set; }
    public string? BtcEventSourceIdentification { get; set; }
    public bool BtcUseInSeminarAndSchoole { get; set; }
    public bool BtcUseInPeriodicalsAndHelpSystems { get; set; }
    public bool IsSubscribedToEmailNewsletter { get; set; }
    public override string ToString() => Name;
}
#nullable disable
