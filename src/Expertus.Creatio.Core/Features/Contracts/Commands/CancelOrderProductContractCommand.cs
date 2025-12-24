using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Contracts.Commands;

public record CancelOrderProductContractCommand(Guid ContractId) : IRequest;
