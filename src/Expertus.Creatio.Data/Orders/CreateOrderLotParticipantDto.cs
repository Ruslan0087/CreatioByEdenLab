namespace Expertus.Creatio.Data.Orders;

public record CreateOrderLotParticipantDto
{
    public string Phone { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
}
