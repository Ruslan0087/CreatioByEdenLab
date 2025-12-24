#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record EdlInvoiceInOrder : BaseEntity
{
    public string? InvoiceURL { get; set; }
    public Guid? OrderId { get; set; }
    public Order? Order { get; set; }
}
#nullable disable
