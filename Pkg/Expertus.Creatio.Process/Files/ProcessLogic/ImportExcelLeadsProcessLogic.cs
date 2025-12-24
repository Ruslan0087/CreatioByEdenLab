using Edenlab.Creatio.Process;
using Expertus.Creatio.Abstractions.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Threading;
using Terrasoft.Common.Threading;
using Terrasoft.Core;

namespace Expertus.Creatio.Process.ProcessLogic
{
    public class ImportExcelLeadsProcessLogic : ProcessLogicBase
    {
        public ImportExcelLeadsProcessLogic(UserConnection userConnection) : base(userConnection)
        {
        }

        public void Import(CancellationToken cancellationToken)
        {
            AsyncPump.Run(async () =>
            {
                var service = ServiceProvider.GetRequiredService<IId3Service>();
                await service.CreateExcelLeadsAsync(cancellationToken);
            });
        }
    }
}
