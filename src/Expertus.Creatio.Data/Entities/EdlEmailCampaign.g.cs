#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record EdlEmailCampaign : BaseEntity
{
    public string Name { get; set; } = null!;
    public Guid? AuthorId { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime StartDate { get; set; }
    public Guid? StatusId { get; set; }
    public string? EsputnikTemplate { get; set; }
    public Guid? EsputnikAccountId { get; set; }
    public Guid TemplateId { get; set; }
    public string? Filter { get; set; }
    public bool IsForSubscribersOnly { get; set; }
    public bool WithCampaignParameter { get; set; }
    public Contact? Author { get; set; }
    public EdlEmailCampaignStatus? Status { get; set; }
    public EdlEsputnikAccount? EsputnikAccount { get; set; }
    public EdlEmailCampaignTemplate? Template { get; set; }

    public override string ToString() => Name;
}
#nullable disable
