using Expertus.Creatio.Abstractions.Compability;
using Expertus.Creatio.Core.Features.Deduplication.Commands;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Deduplication.Handlers;

public class SearchDeduplicationActionHandler : IRequestHandler<SearchDeduplicationActionCommand>
{
    private readonly IDeduplicationActionHelperFactory _deduplicationActionHelperFactory;

    public SearchDeduplicationActionHandler(
        IDeduplicationActionHelperFactory deduplicationActionHelperFactory)
    {
        _deduplicationActionHelperFactory = deduplicationActionHelperFactory;
    }

    public Task<Unit> Handle(SearchDeduplicationActionCommand request, CancellationToken cancellationToken)
    {
        var schema = request.SchemaName ?? string.Empty;
        var schemaNames = schema.Split('|');

        foreach (var schemaNameElement in schemaNames.Where(name => !string.IsNullOrWhiteSpace(name)))
        {
            var actionHelper = _deduplicationActionHelperFactory.Create(schemaNameElement);
            actionHelper.BeginSearch();
        }

        return Unit.Task;
    }
}
