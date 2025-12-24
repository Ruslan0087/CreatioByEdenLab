#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record EdlOrganizationTemplateOnlineOrder : BaseEntity
{
    public Guid? TemplateId { get; set; }
    public Guid? OrganizationId { get; set; }
    public SysModuleReport? Template { get; set; }
    public Account? Organization { get; set; }
}
#nullable disable
