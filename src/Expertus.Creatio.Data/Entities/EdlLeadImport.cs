namespace Expertus.Creatio.Data.Entities;

public partial record EdlLeadImport
{
    public void Complete()
    {
        IsImportCompleted = true;
    }
}
