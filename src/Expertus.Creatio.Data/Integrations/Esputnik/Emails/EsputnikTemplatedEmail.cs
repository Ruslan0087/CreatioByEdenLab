namespace Expertus.Creatio.Data.Integrations.Esputnik.Emails;

public record EsputnikTemplatedEmail(
    string TemplateId,
    EsputnikAccount Account,
    IEnumerable<EsputnikEmailContact> Audience);
