using Edenlab.Creatio.Abstractions.Exceptions;
using Expertus.Creatio.Core.Features.Id3.Users.UpdateDirections;
using Expertus.Creatio.Data.Integrations.Id3;

namespace Expertus.Creatio.Tests.Handlers;

public class UpdateId3UserDirectionsHandlerTests
{
    private readonly UpdateId3UserDirectionsHandler _sut;

    public UpdateId3UserDirectionsHandlerTests()
    {
        var dbContext = new ExpertusTestDbContext();
        _sut = new UpdateId3UserDirectionsHandler(dbContext);
    }

    [Fact]
    public async Task Handle_ShouldThrow_EntityNotFoundException_IfContact_NotFound()
    {
        // act
        var action = () => _sut.Handle(new UpdateId3UserDirectionsCommand("test", new List<UserDirection>()), new CancellationToken());

        // assert
        await action.Should().ThrowAsync<EntityNotFoundException>();
    }
}
