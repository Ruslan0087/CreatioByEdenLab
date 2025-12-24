using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Contracts.Messages.Events.Jobs;
using Expertus.Creatio.Data.Jobs;
using MassTransit;

namespace Expertus.Creatio.Api.Consumers.Events;

public class JobCreatedConsumer : IConsumer<JobCreated>
{
    private readonly IId3Service _id3Service;

    public JobCreatedConsumer(IId3Service id3Service)
    {
        _id3Service = id3Service;
    }

    public async Task Consume(ConsumeContext<JobCreated> context)
    {
        await _id3Service.UpdateJobAsync(
            new UpdateJobDto
            {
                Id = context.Message.Id,
                Name = context.Message.Name,
                MacroJobId = context.Message.MacroJobId,
                Inactive = context.Message.RecordInactive,
                Id3Code = context.Message.Id3Code
            },
            context.CancellationToken);
    }
}
