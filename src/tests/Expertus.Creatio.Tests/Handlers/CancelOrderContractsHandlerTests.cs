using Expertus.Creatio.Core.Features.Contracts.Commands;
using Expertus.Creatio.Core.Features.Contracts.Handlers;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using System.Collections.ObjectModel;

namespace Expertus.Creatio.Tests.Handlers;

public class CancelOrderContractsHandlerTests
{
    private readonly ExpertusTestDbContext _dbContext = new();
    private readonly CancelOrderContractsHandler _sut;

    public CancelOrderContractsHandlerTests()
    {
        _sut = new CancelOrderContractsHandler(_dbContext);
    }

    [Fact]
    public async Task Handle_ShouldNot_CancelContract_IfExists_OrderProduct()
    {
        var orderId = Guid.NewGuid();
        var contractId = Guid.NewGuid();
        var contractStateId = DbConst.Contracts.States.Draft;
        _dbContext.Setup(new Contract
        {
            Id = contractId,
            BtcOrderId = orderId,
            StateId = contractStateId,
            OrderProducts = new Collection<OrderProduct>()
            {
                new()
                {
                    ContractId = contractId
                }
            }
        });

        await _sut.Handle(new CancelOrderContractsCommand(orderId), CancellationToken.None);

        var contract = await _dbContext.Contracts.FindAsync(contractId, CancellationToken.None);
        contract!.StateId.Should().Be(contractStateId);
    }

    [Fact]
    public async Task Handle_ShouldNot_CancelContract_IfStateIsNotDraft()
    {
        var orderId = Guid.NewGuid();
        var contractId = Guid.NewGuid();
        var contractStateId = Guid.NewGuid();
        _dbContext.Setup(new Contract
        {
            Id = contractId,
            BtcOrderId = orderId,
            StateId = contractStateId,
            OrderProducts = new Collection<OrderProduct>()
        });

        await _sut.Handle(new CancelOrderContractsCommand(orderId), CancellationToken.None);

        var contract = await _dbContext.Contracts.FindAsync(contractId, CancellationToken.None);
        contract!.StateId.Should().Be(contractStateId);
    }

    [Fact]
    public async Task Handle_Should_CancelContract_IfNotExists_OrderProduct()
    {
        var orderId = Guid.NewGuid();
        var contractId = Guid.NewGuid();
        _dbContext.Setup(new Contract
        {
            Id = contractId,
            BtcOrderId = orderId,
            StateId = DbConst.Contracts.States.Draft,
            OrderProducts = new Collection<OrderProduct>()
        });

        await _sut.Handle(new CancelOrderContractsCommand(orderId), CancellationToken.None);

        var contract = await _dbContext.Contracts.FindAsync(contractId, CancellationToken.None);
        contract!.StateId.Should().Be(DbConst.Contracts.States.Canceled);
    }
}
