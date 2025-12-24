using Expertus.Creatio.Data.Orders;
using MediatR;
using System;
using System.Collections.Generic;

namespace Expertus.Creatio.Core.Features.Id3.Orders.Commands;

public record CreateId3OrderCommand : IRequest<Guid>
{
    public string Number { get; set; } = null!;
    public bool? OnlinePay { get; set; }
    public string? UserId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string? Edrpou { get; set; }
    public string? Company { get; set; }
    public CreateOrderDeliveryDto? Delivery { get; set; }
    public IEnumerable<CreateOrderLotDto> Items { get; set; } = null!;
}
