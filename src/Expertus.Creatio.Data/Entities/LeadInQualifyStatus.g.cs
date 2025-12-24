#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record LeadInQualifyStatus : BaseEntityInStage
{
    public Guid? LeadId { get; set; }
    public Guid? QualifyStatusId { get; set; }
    public Lead? Lead { get; set; }
    public QualifyStatus? QualifyStatus { get; set; }
}
#nullable disable
