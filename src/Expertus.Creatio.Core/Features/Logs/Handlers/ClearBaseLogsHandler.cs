using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Core.Features.Logs.Commands;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Logs.Handlers;

public class ClearBaseLogsHandler : IRequestHandler<ClearBaseLogsCommand>
{
    private readonly ILogBaseRepository _logBaseRepository;
    private readonly IDateTimeService _dateTimeService;
    private readonly ILogger<ClearBaseLogsHandler> _logger;

    public ClearBaseLogsHandler(
        ILogBaseRepository logBaseRepository,
        IDateTimeService dateTimeService,
        ILogger<ClearBaseLogsHandler> logger)
    {
        _logBaseRepository = logBaseRepository;
        _dateTimeService = dateTimeService;
        _logger = logger;
    }

    public async Task<Unit> Handle(ClearBaseLogsCommand command, CancellationToken cancellationToken)
    {
        var createdOn = _dateTimeService.UtcNow.Date.AddDays(-7);
        var totalDeletedRecordCount = await _logBaseRepository.DeleteOldRecordsAsync(createdOn, cancellationToken);
        _logger.LogInformation("Deleted {TotalRecordCount} records from BTCLogBase table", totalDeletedRecordCount);
        return Unit.Value;
    }
}
