namespace Expertus.Creatio.Contracts.Messages.Events.Jobs;

public class JobCreated
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public Guid? MacroJobId { get; set; }
    public string? Id3Code { get; set; }
    public bool RecordInactive { get; set; }
}
