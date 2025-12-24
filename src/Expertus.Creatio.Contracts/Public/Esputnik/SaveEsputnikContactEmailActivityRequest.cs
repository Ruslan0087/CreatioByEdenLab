namespace Expertus.Creatio.Contracts.Public.Esputnik;

public record SaveEsputnikContactEmailActivityRequest
{
    public string? ExternalRequestId { get; init; }

    public string? ExternalCustomerId { get; init; }

    public string? ActivityStatus { get; init; }

    public string? MediaType { get; init; }

    public DateTime? ActivityDateTime { get; init; }
}
