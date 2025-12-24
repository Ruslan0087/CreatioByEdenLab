using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.OrderProducts.Queries;

public record CalculateOrderProductEndDateQuery : IRequest<DateTime?>
{
    public Guid OrderId { get; set; }
    public DateTime StartDate { get; set; }
    public int Interval { get; set; }
    public Guid? ProductId { get; set; }
    public Guid? LotId { get; set; }
}
