using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Esputnik.ContactActivities;

public record EsputnikGetContactActivity
{
    private readonly string? _stringContactId;
    private readonly string? _stringAudienceId;

    [JsonPropertyName("offset")]
    public Guid Id { get; init; }

    [JsonPropertyName("externalRequestId")]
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

    [JsonIgnore]
    public Guid? AudienceId { get; private set; }

    [JsonPropertyName("externalCustomerId")]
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

    [JsonIgnore]
    public Guid? ContactId { get; private set; }

    [JsonPropertyName("activityStatus")]
    public string? Status { get; init; }

    [JsonPropertyName("mediaType")]
    public string? MediaType { get; init; }

    [JsonPropertyName("activityDateTime")]
    public DateTime? UpdateDateTime { get; init; }
}
