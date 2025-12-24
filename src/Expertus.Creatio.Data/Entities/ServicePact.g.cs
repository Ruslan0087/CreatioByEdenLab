#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record ServicePact : BaseEntity
{
    public string Name { get; set; } = null!;
    public Guid StatusId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public Guid? OwnerId { get; set; }
    public Guid TypeId { get; set; }
    public string? Number { get; set; }
    public Guid? ServiceProviderId { get; set; }
    public Guid? ServiceProviderContactId { get; set; }
    public string? Notes { get; set; }
    public Guid CalendarId { get; set; }
    public Guid? SupportLevelId { get; set; }
    public ServicePactStatus? Status { get; set; }
    public Contact? Owner { get; set; }
    public ServicePactType? Type { get; set; }
    public Account? ServiceProvider { get; set; }
    public Contact? ServiceProviderContact { get; set; }
    public Calendar? Calendar { get; set; }
    public SupportLevel? SupportLevel { get; set; }

    public override string ToString() => Name;
}
#nullable disable
