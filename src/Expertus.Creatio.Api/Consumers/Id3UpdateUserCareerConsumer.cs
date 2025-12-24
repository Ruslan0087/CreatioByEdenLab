using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Contracts.Messages.Id3;
using MassTransit;

namespace Expertus.Creatio.Api.Consumers;

public class Id3UpdateUserCareerConsumer : IConsumer<Id3UpdateUserCareer>
{
    private readonly IId3Service _id3Service;

    public Id3UpdateUserCareerConsumer(IId3Service id3Service)
    {
        _id3Service = id3Service;
    }

    public async Task Consume(ConsumeContext<Id3UpdateUserCareer> context)
    {
        await _id3Service.UpdateUserCareerAsync(context.Message.UserCareerId, context.CancellationToken);
    }
}
