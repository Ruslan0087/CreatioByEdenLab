namespace Expertus.Creatio.Data.Entities;

public partial record EdlEsputnikAccountDirection
{
    public ICollection<EdlDirectionInContact> DirectionInContacts { get; set; } = null!;
}
