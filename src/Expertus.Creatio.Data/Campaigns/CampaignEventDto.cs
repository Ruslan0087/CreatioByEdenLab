namespace Expertus.Creatio.Data.Campaigns;

public class CampaignEventDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string? BtcCampaniaEventId { get; set; }
    public string? BtcEventSourceIdentification { get; set; }
    public bool BtcUseInSeminarAndSchoole { get; set; }
    public bool BtcUseInPeriodicalsAndHelpSystems { get; set; }
    public bool IsSubscribedToEmailNewsletter { get; set; }
}
