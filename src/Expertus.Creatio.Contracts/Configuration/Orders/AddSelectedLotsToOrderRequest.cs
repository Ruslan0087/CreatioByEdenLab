using System.Collections.Generic;

namespace Expertus.Creatio.Contracts.Configuration.Orders;

public class AddSelectedLotsToOrderRequest
{
    public IEnumerable<Guid> Lots { get; set; } = null!;
}
