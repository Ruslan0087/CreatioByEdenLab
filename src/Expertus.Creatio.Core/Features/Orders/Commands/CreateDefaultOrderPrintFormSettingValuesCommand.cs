using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Orders.Commands;

public record CreateDefaultOrderPrintFormSettingValuesCommand(Guid OrderId, Guid PrintFormId) : IRequest;
