namespace Expertus.Creatio.Contracts.Configuration.Activities;

public class ActivityValidateRecallThresholdRequest
{
    public Guid CallResultTypeId { get; set; }
    public bool NoCall { get; set; }
}
