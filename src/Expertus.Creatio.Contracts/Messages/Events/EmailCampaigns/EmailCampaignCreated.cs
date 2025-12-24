namespace Expertus.Creatio.Contracts.Messages.Events.EmailCampaigns;

public class EmailCampaignCreated
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public Guid StatusId { get; set; }
    public DateTime StartDate { get; set; }
    public Guid? EsputnikAccountId { get; set; }
}
