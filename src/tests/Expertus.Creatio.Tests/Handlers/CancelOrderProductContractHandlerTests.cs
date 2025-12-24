using Expertus.Creatio.Core.Features.Contracts.Commands;
using Expertus.Creatio.Core.Features.Contracts.Handlers;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;

namespace Expertus.Creatio.Tests.Handlers;

public class CancelOrderProductContractHandlerTests
{
    private readonly ExpertusTestDbContext _dbContext = new();
    private readonly CancelOrderProductContractHandler _sut;

    public CancelOrderProductContractHandlerTests()
    {
        _sut = new CancelOrderProductContractHandler(_dbContext);
    }

    [Fact]
    public async Task Handle_ShouldNot_CancelContract_IfExists_OrderProduct()
    {
        var contractId = Guid.NewGuid();
        var contractStateId = Guid.NewGuid();
        _dbContext.Setup(new Contract
        {
            Id = contractId,
            StateId = contractStateId
        });
        _dbContext.Setup(new OrderProduct
        {
            ContractId = contractId
        });

        await _sut.Handle(new CancelOrderProductContractCommand(contractId), CancellationToken.None);

        var contract = await _dbContext.Contracts.FindAsync(contractId, CancellationToken.None);
        contract!.StateId.Should().Be(contractStateId);
    }

    [Fact]
    public async Task Handle_Should_CancelContract_IfNotExists_OrderProduct()
    {
        var contractId = Guid.NewGuid();
        _dbContext.Setup(new Contract
        {
            Id = contractId,
            StateId = Guid.NewGuid()
        });

        await _sut.Handle(new CancelOrderProductContractCommand(contractId), CancellationToken.None);

        var contract = await _dbContext.Contracts.FindAsync(contractId, CancellationToken.None);
        contract!.StateId.Should().Be(DbConst.Contracts.States.Canceled);
    }
}
