using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Contracts.Commands;

public record struct UpdateOrderContractGuaranteeCommand(Guid OrderId, bool IsGuarantee) : IRequest;
