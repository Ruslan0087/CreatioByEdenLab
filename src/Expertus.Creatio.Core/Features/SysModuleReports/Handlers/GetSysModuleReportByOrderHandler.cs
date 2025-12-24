using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.SysModuleReports.Queries;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.SysModuleReports.Handlers;

public class GetSysModuleReportByOrderHandler : IRequestHandler<GetSysModuleReportByOrderQuery, Guid?>
{
    private readonly IDbContext _dbContext;
    public GetSysModuleReportByOrderHandler(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Guid?> Handle(GetSysModuleReportByOrderQuery request, CancellationToken cancellationToken)
    {
        return await _dbContext.OrganizationTemplateOnlineOrders
            .AsNoTracking()
            .Where(x => x.Accounts.Any(
                acc => acc.Id == x.OrganizationId && acc.Orders.Any(
                    ord => ord.BtcOrganizationId == acc.Id && ord.Id == request.OrderId)))
            .Select(x => x.TemplateId)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
