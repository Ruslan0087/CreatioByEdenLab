#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record Document : BaseEntity
{
    public string Number { get; set; } = null!;
    public DateTime Date { get; set; }
    public Guid TypeId { get; set; }
    public Guid? AccountId { get; set; }
    public Guid? ContactId { get; set; }
    public Guid OwnerId { get; set; }
    public string? Notes { get; set; }
    public decimal PaymentAmount { get; set; }
    public decimal PrimaryPaymentAmount { get; set; }
    public DateTime? PaymentDate { get; set; }
    public Guid? OrderId { get; set; }
    public Guid? ContractId { get; set; }
    public Guid StateId { get; set; }
    public bool EdlIsSettingsModified { get; set; }
    public Guid? EdlTemplateId { get; set; }
    public DocumentType? Type { get; set; }
    public Account? Account { get; set; }
    public Contact? Contact { get; set; }
    public Contact? Owner { get; set; }
    public Order? Order { get; set; }
    public Contract? Contract { get; set; }
    public DocumentState? State { get; set; }
    public SysModuleReport? EdlTemplate { get; set; }

    public override string ToString() => Number;
}
#nullable disable
