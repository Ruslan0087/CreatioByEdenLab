namespace Expertus.Creatio.Data.Entities;

public partial record Contract
{
    public ICollection<OrderProduct> OrderProducts { get; set; } = null!;

    public void SetConsignee(Guid? contactId)
    {
        if (BtcConsigneeId is null && EdlConsigneeAccountId is null)
        {
            BtcConsigneeId = contactId;
        }
    }

    public void SetGuarantee(bool isGuarantee)
    {
        BtcGuarantee = isGuarantee;
    }
}
