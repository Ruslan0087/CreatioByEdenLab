using Edenlab.Creatio.Abstractions;
using System.Threading.Tasks;
using System.Threading;
using Terrasoft.Core.DB;
using MediatR;
using Expertus.Creatio.Core.Features.NumberGeneration.Commands;

namespace Expertus.Creatio.Core.Features.NumberGeneration.Handlers;

public class GenerateEntitySequenceNumberHandler : IRequestHandler<GenerateEntitySequenceNumberCommand, int>
{
    private readonly IUserContext _userContext;

    public GenerateEntitySequenceNumberHandler(
        IUserContext userContext)
    {
        _userContext = userContext;
    }

    public Task<int> Handle(GenerateEntitySequenceNumberCommand request, CancellationToken cancellationToken)
    {
        var lastNumber = new SequenceMap(_userContext.Connection).GetByNameOrDefault(request.SequenceName)
            .GetNextValue();
        return Task.FromResult(lastNumber);
    }
}
