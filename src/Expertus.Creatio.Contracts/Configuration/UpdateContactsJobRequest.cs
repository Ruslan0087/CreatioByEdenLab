namespace Expertus.Creatio.Contracts.Configuration;

public record UpdateContactsJobRequest
{
    public Guid CurrentJobId { get; set; }
    public Guid NewJobId { get; set; }
}
