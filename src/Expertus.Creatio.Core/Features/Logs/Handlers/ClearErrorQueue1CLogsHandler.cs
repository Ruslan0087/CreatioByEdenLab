using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Core.Features.Logs.Commands;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Logs.Handlers;

public class ClearErrorQueue1CLogsHandler : IRequestHandler<ClearErrorQueue1CLogsCommand>
{
    private const int ChunkSize = 10000;
    private readonly IErrorQueue1CRepository _errorQueue1CRepository;
    private readonly IDateTimeService _dateTimeService;
    private readonly ILogger<ClearErrorQueue1CLogsHandler> _logger;

    public ClearErrorQueue1CLogsHandler(
        IErrorQueue1CRepository errorQueue1CRepository,
        IDateTimeService dateTimeService,
        ILogger<ClearErrorQueue1CLogsHandler> logger)
    {
        _errorQueue1CRepository = errorQueue1CRepository;
        _dateTimeService = dateTimeService;
        _logger = logger;
    }

    public async Task<Unit> Handle(ClearErrorQueue1CLogsCommand command, CancellationToken cancellationToken)
    {
        var totalDeletedRecordCount = 0;
        var createdOn = _dateTimeService.UtcNow.Date.AddDays(-10);
        var deletedRecordCount = ChunkSize;
        while (deletedRecordCount == ChunkSize)
        {
            deletedRecordCount = await _errorQueue1CRepository.DeleteOldRecordsAsync(createdOn, ChunkSize, cancellationToken);
            totalDeletedRecordCount += deletedRecordCount;
        }

        _logger.LogInformation("Deleted {TotalRecordCount} records from 1C error queues", totalDeletedRecordCount);
        return Unit.Value;
    }
}
