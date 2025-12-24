namespace Expertus.Creatio.Data.Jobs;

public record UpdateJobDto
{
    public Guid Id { get; set; }

    public string? Name { get; set; }

    public Guid? MacroJobId { get; set; }

    public bool Inactive { get; set; }

    public string? Id3Code { get; set; }
}
