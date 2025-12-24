using Edenlab.Creatio.Process;
using Expertus.Creatio.Abstractions.Services;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terrasoft.Common;

namespace Expertus.Creatio.Process.UserTasks
{
    internal class PrepareOrderPrintFormsDocumentsUserTaskRequest : IUserTaskRequest<(bool Success, string Error)>
    {
        public Guid FileExtensionId { get; set; }
        public Guid OrderId { get; set; }
        public ICompositeObjectList<ICompositeObject> PrintForms { get; set; }
    }


    internal class PrepareOrderPrintFormsDocumentsUserTask
        : IUserTaskRequestHandler<PrepareOrderPrintFormsDocumentsUserTaskRequest, (bool Success, string Error)>
    {
        private readonly IDocumentsService _documentsService;
        private readonly ILogger<PrepareOrderPrintFormsDocumentsUserTask> _logger;

        public PrepareOrderPrintFormsDocumentsUserTask(
            IDocumentsService documentsService,
            ILogger<PrepareOrderPrintFormsDocumentsUserTask> logger)
        {
            _documentsService = documentsService;
            _logger = logger;
        }

        public async Task<(bool Success, string Error)> HandleAsync(PrepareOrderPrintFormsDocumentsUserTaskRequest request,
            CancellationToken cancellationToken = new CancellationToken())
        {
            var exceptions = new List<Exception>();
            var printFormsDto = request.PrintForms.Select(x => x as IDictionary<string, object>);
            foreach (var printForm in printFormsDto)
            {
                try
                {
                    await PrepareOrderPrintFormDocumentAsync(printForm, request.FileExtensionId, cancellationToken);
                }
                catch (Exception ex)
                {
                    exceptions.Add(ex);
                }
            }
            if (exceptions.Count == 0)
            {
                return (true, null);
            }

            var exception = new AggregateException(exceptions);
            _logger.LogError(exception,
                "One or more errors occurred while preparing the documents for the order with {@OrderId}",
                request.OrderId);

            return (false, $"One or more errors occurred while preparing the documents for the order with {request.OrderId}");
        }

        private async Task PrepareOrderPrintFormDocumentAsync(
            IDictionary<string,object> printForm,
            Guid fileExtensionId,
            CancellationToken cancellationToken)
        {
            var printFormId = (Guid?)printForm?["PrintFormId"];
            var recordId = (Guid?)printForm?["RecordId"];
            if (printFormId is null)
            {
                throw new ArgumentNullException(nameof(printFormId));
            }
            if (recordId is null)
            {
                throw new ArgumentNullException(nameof(recordId));
            }

            await _documentsService.PreparePrintFormDocumentAsync(printFormId.Value, recordId.Value, fileExtensionId, cancellationToken);
        }
    }
}
