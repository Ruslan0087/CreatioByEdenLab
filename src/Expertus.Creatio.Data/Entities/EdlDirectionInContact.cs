namespace Expertus.Creatio.Data.Entities;

public partial record EdlDirectionInContact
{
    public ICollection<EdlEsputnikAccountDirection> EsputnikAccountDirections { get; set; } = null!;
}
