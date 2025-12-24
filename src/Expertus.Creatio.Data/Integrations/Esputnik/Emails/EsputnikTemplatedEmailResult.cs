namespace Expertus.Creatio.Data.Integrations.Esputnik.Emails;

public record EsputnikTemplatedEmailResult(
    EsputnikTemplatedEmailStatus Status, IEnumerable<EsputnikEmailContact>? Audience = null);
