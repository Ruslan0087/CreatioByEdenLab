namespace Expertus.Creatio.Contracts.EmailCampaigns;

public record EsputnikContactEmailActivity
{
    private readonly string? _stringContactId;
    private readonly string? _stringAudienceId;

    public string? StringAudienceId
    {
        get
        {
            return _stringAudienceId;
        }

        init
        {
            _stringAudienceId = value;
            if (!string.IsNullOrEmpty(_stringAudienceId) && Guid.TryParse(value, out var audienceId))
            {
                AudienceId = audienceId;
            }
        }
    }

    public Guid? AudienceId { get; private set; }

    public string? StringContactId
    {
        get
        {
            return _stringContactId;
        }

        init
        {
            _stringContactId = value;
            if (!string.IsNullOrEmpty(_stringContactId) && Guid.TryParse(value, out var contactId))
            {
                ContactId = contactId;
            }
        }
    }

    public Guid? ContactId { get; private set; }

    public string? Status { get; init; }

    public DateTime? UpdateDateTime { get; init; }

    public string? MediaType { get; init; }
}
