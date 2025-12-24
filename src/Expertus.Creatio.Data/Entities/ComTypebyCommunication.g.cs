#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record ComTypebyCommunication : BaseEntity
{
    public Guid? CommunicationTypeId { get; set; }
    public Guid? CommunicationId { get; set; }

    public CommunicationType? CommunicationType { get; set; }
    public Communication? Communication { get; set; }
}
#nullable disable
