namespace Expertus.Creatio.Data.Integrations.Esputnik.Emails;

public record EsputnikEmailContact(Guid ContactId, Guid AudienceId, string Email)
{
    public string? Status { get; set; }
}
