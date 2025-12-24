using Edenlab.Creatio.Process;
using Expertus.Creatio.Process.UserTasks;

namespace Terrasoft.Core.Process.Configuration
{
    public partial class EdlSetDateFinishOrderProductUserTask
    {
        protected override bool InternalExecute(ProcessExecutingContext context)
        {
            var mediator = new ExpertusUserTaskMediator(context.UserConnection);
            var result = mediator.Send(new SetDateFinishOrderProductUserTaskRequest
            {
                OrderProductId = Id,
                Interval = Interval,
                LotId = LotId,
                OrderId = OrderId,
                ProductId = ProductId,
                StartDate = StartDate
            }, context.CancellationToken);

            if (result.HasValue)
            {
                isNewDateFinish = true;
                DateFinish = result.Value;
            }

            return true;
        }
    }
}

