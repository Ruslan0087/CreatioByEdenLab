using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Core.Features.Logs.Commands;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Logs.Handlers;

public class ClearSTLogsHandler : IRequestHandler<ClearSTLogsCommand>
{
    private readonly ISTLogRepository _sTLogRepository;
    private readonly IDateTimeService _dateTimeService;
    private readonly ILogger<ClearSTLogsHandler> _logger;

    public ClearSTLogsHandler(
        ISTLogRepository sTLogRepository,
        IDateTimeService dateTimeService,
        ILogger<ClearSTLogsHandler> logger)
    {
        _sTLogRepository = sTLogRepository;
        _dateTimeService = dateTimeService;
        _logger = logger;
    }

    public async Task<Unit> Handle(ClearSTLogsCommand command, CancellationToken cancellationToken)
    {
        var createdOn = _dateTimeService.UtcNow.Date.AddDays(-7);
        var totalDeletedRecordCount = await _sTLogRepository.DeleteOldRecordsAsync(createdOn, cancellationToken);
        _logger.LogInformation("Deleted {TotalRecordCount} records from BTCLogST table", totalDeletedRecordCount);
        return Unit.Value;
    }
}
