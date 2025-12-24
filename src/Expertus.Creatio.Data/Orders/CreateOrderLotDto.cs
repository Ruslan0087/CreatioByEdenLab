namespace Expertus.Creatio.Data.Orders;

public record CreateOrderLotDto
{
    public Guid Id { get; set; }
    public DateTime StartDate { get; set; }
    public CreateOrderLotParticipantDto? Participant { get; set; }
    public Guid? ParticipantContactId { get; set; }
}
