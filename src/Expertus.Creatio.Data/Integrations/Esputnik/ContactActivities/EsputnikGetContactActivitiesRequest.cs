namespace Expertus.Creatio.Data.Integrations.Esputnik.ContactActivities;

public record EsputnikGetContactActivitiesRequest
{
    private static readonly TimeZoneInfo _estTimeZone = TimeZoneInfo.FindSystemTimeZoneById("E. Europe Standard Time");

    public Guid? LastContactActivityId { get; set; }

    public int MaxRows { get; init; }

    public string DateFrom { get; }

    public string DateTo { get; }

    public EsputnikGetContactActivitiesRequest(DateTime dateFrom, DateTime dateTo)
    {
        DateFrom = TimeZoneInfo.ConvertTimeFromUtc(dateFrom, _estTimeZone).ToString("s");
        DateTo = TimeZoneInfo.ConvertTimeFromUtc(dateTo, _estTimeZone).ToString("s");
    }

    public object ToQueryParams()
    {
        return new
        {
            offset = LastContactActivityId,
            maxrows = MaxRows,
            dateFrom = DateFrom,
            dateTo = DateTo
        };
    }
}
