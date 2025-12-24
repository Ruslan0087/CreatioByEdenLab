#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BaseAddress : BaseEntity
{
    public Guid? AddressTypeId { get; set; }
    public Guid? CountryId { get; set; }
    public Guid? RegionId { get; set; }
    public Guid? CityId { get; set; }
    public string? Address { get; set; }
    public string? Zip { get; set; }
    public bool Primary { get; set; }
    public string? FullAddress { get; set; }
    public AddressType? AddressType { get; set; }
    public Country? Country { get; set; }
    public Region? Region { get; set; }
    public City? City { get; set; }
}
#nullable disable
