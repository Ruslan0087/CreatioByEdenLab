using Edenlab.Creatio.Process;
using Expertus.Creatio.Core.Features.Deduplication.Commands;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terrasoft.Common.Threading;
using Terrasoft.Configuration;
using Terrasoft.Core;

namespace Expertus.Creatio.Process.ProcessLogic
{
    public class DeduplicationActionProcessIncomingModel
    {
        public List<Guid> DuplicateRecordIds { get; set; }
        public string SchemaName { get; set; }
        public int DuplicateGroupId { get; set; }
        public Guid OperationId { get; set; }
        public Dictionary<string, string> ResolvedConflicts { get; set; }
    }

    public class DeduplicationActionProcessLogic : ProcessLogicBase
    {
        private readonly IMediator _mediator;

        public DeduplicationActionProcessLogic(UserConnection userConnection)
            : base(userConnection)
        {
            _mediator = ServiceProvider.GetRequiredService<IMediator>();
        }

        public void ExecuteOperation(DeduplicationActionProcessIncomingModel model, CancellationToken cancellationToken)
        {
            AsyncPump.Run(async () =>
            {
                if (model.OperationId == DeduplicationConsts.SearchOperationId)
                {
                    await _mediator.Send(new SearchDeduplicationActionCommand(model.SchemaName), cancellationToken);
                }

                if (model.OperationId == DeduplicationConsts.MergeOperationId)
                {
                    var command = new MergeDeduplicationActionCommand
                    {
                        SchemaName = model.SchemaName,
                        DuplicateGroupId = model.DuplicateGroupId,
                        ResolvedConflicts = model.ResolvedConflicts,
                        DuplicateRecordIds = model.DuplicateRecordIds
                    };
                    await _mediator.Send(command, cancellationToken);
                }
            });
        }
    }
}
