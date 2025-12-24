using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.SysModuleReports.Queries;

public record GetSysModuleReportByOrderQuery(Guid OrderId) : IRequest<Guid?>;
