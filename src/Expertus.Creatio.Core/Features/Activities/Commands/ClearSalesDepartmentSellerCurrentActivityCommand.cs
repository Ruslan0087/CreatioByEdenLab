using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Activities.Commands;

public record ClearSalesDepartmentSellerCurrentActivityCommand(Guid ActivityId) : IRequest;
