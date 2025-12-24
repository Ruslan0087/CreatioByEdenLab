#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BaseEntityInStage : BaseEntity
{
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public Guid? OwnerId { get; set; }
    public bool Historical { get; set; }
    public Contact? Owner { get; set; }
}
#nullable disable
