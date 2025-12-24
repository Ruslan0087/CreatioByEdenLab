namespace Expertus.Creatio.Data.Entities;

public partial record EdlOrganizationTemplateOnlineOrder
{
    public ICollection<Account> Accounts { get; set; } = null!;
}
