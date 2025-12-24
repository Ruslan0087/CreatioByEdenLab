#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BaseEntity : Edenlab.Creatio.EntityFramework.Models.IEntity
{
    public Guid Id { get; set; }
    public Guid? CreatedById { get; set; }
    public DateTime? CreatedOn { get; set; }
    public Guid? ModifiedById { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public int ProcessListeners { get; set; }

    public Contact? CreatedBy { get; set; }
    public Contact? ModifiedBy { get; set; }
}
#nullable disable
