#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record EdlDirectionInContact : BaseEntity
{
    public Guid? DirectionId { get; set; }
    public bool IsSubscribedToEmailNewsletter { get; set; }
    public bool HasAccessToDirectionBase { get; set; }
    public Guid? ContactId { get; set; }
    public Guid? SubscriptionStatusSourceId { get; set; }
    public BtcGoods? Direction { get; set; }
    public Contact? Contact { get; set; }
    public EdlSubscriptionStatusSource? SubscriptionStatusSource { get; set; }
}
#nullable disable
