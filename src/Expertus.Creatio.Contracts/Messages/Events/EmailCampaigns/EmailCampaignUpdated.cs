using System.Collections.Generic;

namespace Expertus.Creatio.Contracts.Messages.Events.EmailCampaigns;

public class EmailCampaignUpdated
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public Guid StatusId { get; set; }
    public DateTime StartDate { get; set; }
    public Guid? EsputnikAccountId { get; set; }

    public List<string> ChangedProperties { get; set; } = null!;
}
