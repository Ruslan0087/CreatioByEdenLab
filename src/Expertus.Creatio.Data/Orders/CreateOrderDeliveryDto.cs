namespace Expertus.Creatio.Data.Orders;

public record CreateOrderDeliveryDto
{
    public string? Area { get; set; }
    public string? City { get; set; }
    public string? Region { get; set; }
    public string? Street { get; set; }
    public string? House { get; set; }
    public string? Apartment { get; set; }
    public string? Box { get; set; }
    public string? Postcode { get; set; }
    public string? OrganizationName { get; set; }
}
