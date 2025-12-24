#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record GeneratedWebForm : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string ExternalURL { get; set; } = null!;
    public string? ReturnURL { get; set; }
    public string? EntityDefaultValues { get; set; }
    public string? FormFields { get; set; }
    public string? Body { get; set; }
    public Guid StateId { get; set; }
    public string? Notes { get; set; }
    public Guid OwnerId { get; set; }
    public bool CreateContact { get; set; }
    public Guid? TypeId { get; set; }
    public Guid? IdentificationProcessId { get; set; }
    public bool IsFbWebForm { get; set; }
    public string? WebPageName { get; set; }
    public LendingState? State { get; set; }
    public Contact? Owner { get; set; }
    public LandingType? Type { get; set; }
    public WebFormContactIdentifier? IdentificationProcess { get; set; }

    public override string ToString() => Name;
}
#nullable disable
