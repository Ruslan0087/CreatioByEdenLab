using Edenlab.Creatio.Tests.Unit.Sdk.AutoFixture;
using Expertus.Creatio.Core.Features.Contracts.Commands;
using Expertus.Creatio.Core.Features.Contracts.Handlers;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Logging;

namespace Expertus.Creatio.Tests.Handlers;

public class MergeContractsFromOrderHandlerTests
{
    private readonly ExpertusTestDbContext _dbContext = new();
    private readonly MergeContractsFromOrderHandler _sut;
    private readonly CreatioFixture _fixture = new();
    private readonly ILogger<MergeContractsFromOrderHandler> _logger
    = NullLogger<MergeContractsFromOrderHandler>.Instance;

    public MergeContractsFromOrderHandlerTests()
    {
        _sut = new MergeContractsFromOrderHandler(_dbContext, _logger);
    }

    [Fact]
    public async Task Handle_ShouldReturn_EmptyEnumerable_WhenNotFoundOrderProducts()
    {
        var result = await _sut.Handle(new MergeContractsFromOrderCommand(Guid.NewGuid()), CancellationToken.None);

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_ShouldCreate_NewContract_WhenNotFilled_Property_ContractId()
    {
        var orderId = Guid.NewGuid();
        var order = _fixture.Build<Order>()
            .With(x => x.Id, orderId)
            .Create();
        _dbContext.Setup(order);
        var product = _fixture.Build<Product>()
            .With(x => x.BtcProductTypeId, DbConst.Products.NomenclatureTypes.Main)
            .Do(x => x.BtcLeadProduct = _fixture.Build<Product>()
                .With(y => y.BtcFormatProductId, DbConst.Products.Formats.ElectronicVersion)
                .Do(u => u.BtcMainProduct2 = _fixture.Build<Product>()
                    .With(y => y.BtcMainProductTypeId, DbConst.Products.MainProductTypes.Periodicals)
                    .Create())
                .Create())
            .Create();
        _dbContext.Setup(product);
        var orderProduct = _fixture.Build<OrderProduct>()
            .With(x => x.OrderId, orderId)
            .With(x => x.ProductId, product.Id)
            .With(x => x.ContractId, (Guid?)null)
            .Create();
        _dbContext.Setup(orderProduct);

        await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        var contracts = await _dbContext.Contracts.ToListAsync();
        contracts.Should().OnlyContain(x => x.Id == orderProduct.ContractId);
    }

    [Fact]
    public async Task Handle_ShouldNotCreate_NewContract_WhenFoundCancelledOrder()
    {
        var orderId = Guid.NewGuid();
        var order = _fixture.Build<Order>()
            .With(x => x.Id, orderId)
            .Create();
        _dbContext.Setup(order);
        var product = _fixture.Build<Product>()
            .With(x => x.BtcProductTypeId, DbConst.Products.NomenclatureTypes.Main)
            .Do(x => x.BtcLeadProduct = _fixture.Build<Product>()
                .With(y => y.BtcFormatProductId, DbConst.Products.Formats.ElectronicVersion)
                .Do(u => u.BtcMainProduct2 = _fixture.Build<Product>()
                    .With(y => y.BtcMainProductTypeId, DbConst.Products.MainProductTypes.Periodicals)
                    .Create())
                .Create())
            .Create();
        _dbContext.Setup(product);
        var contract = _fixture.Build<Contract>()
            .With(x => x.BtcOrderId, orderId)
            .With(x => x.StateId, DbConst.Contracts.States.Canceled)
            .Create();
        _dbContext.Setup(contract);
        var orderProduct = _fixture.Build<OrderProduct>()
            .With(x => x.OrderId, orderId)
            .With(x => x.ProductId, product.Id)
            .With(x => x.ContractId, (Guid?)null)
            .Create();
        _dbContext.Setup(orderProduct);

        await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        var contracts = await _dbContext.Contracts.ToListAsync();
        contracts.Should().OnlyContain(x => x.Id == contract.Id && x.StateId != DbConst.Contracts.States.Canceled);
    }

    [Fact]
    public async Task Handle_ShouldCorrectMap_ContractProperties_FromOrder()
    {
        var orderId = Guid.NewGuid();
        var order = _fixture.Build<Order>()
            .With(x => x.Id, orderId)
            .With(x => x.BtcIsWarranty, true)
            .Create();
        _dbContext.Setup(order);
        var product = _fixture.Build<Product>()
            .With(x => x.BtcProductTypeId, DbConst.Products.NomenclatureTypes.Main)
            .Do(x => x.BtcLeadProduct = _fixture.Build<Product>()
                .With(y => y.BtcFormatProductId, DbConst.Products.Formats.ElectronicVersion)
                .Do(u => u.BtcMainProduct2 = _fixture.Build<Product>()
                    .With(y => y.BtcMainProductTypeId, DbConst.Products.MainProductTypes.Periodicals)
                    .Create())
                .Create())
            .Create();
        _dbContext.Setup(product);
        var orderProduct = _fixture.Build<OrderProduct>()
            .With(x => x.OrderId, orderId)
            .With(x => x.ProductId, product.Id)
            .With(x => x.ContractId, (Guid?)null)
            .Create();
        _dbContext.Setup(orderProduct);

        await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        var contract = _dbContext.Contracts.First();
        contract.Number.Should().Be(order.Number);
        contract.OwnerId.Should().Be(order.OwnerId);
        contract.BtcPrintContract.Should().EndWith(order.BtcOrganization!.AlternativeName);
        contract.BtcOrderId.Should().Be(order.Id);
        contract.BtcPaymentScenarioId.Should().Be(order.BtcPaymentMethodId);
        contract.EndDate.Should().Be(order.BtcContractDate);
        contract.BtcPaymentDate1.Should().Be(order.BtcDatePaymentOfParts1);
        contract.BtcPaymentDate2.Should().Be(order.BtcDatePaymentOfParts2);
        contract.BtcPaymentDate3.Should().Be(order.BtcDatePaymentOfParts3);
        contract.BtcPaymentDatePostoplata.Should().Be(order.BtcDateGaranty);
        contract.BtcPaymentDateAvans.Should().Be(order.BtcPlanDate);
        contract.AccountId.Should().Be(order.AccountId);
        contract.CustomerBillingInfoId.Should().Be(order.BtcClientDetailsId);
        contract.BtcContactId.Should().Be(order.ContactId);
        contract.OurCompanyId.Should().Be(order.BtcOrganizationId);
        contract.SupplierBillingInfoId.Should().Be(order.BtcOurDetailsId);
        contract.BtcGuarantee.Should().Be(order.BtcIsWarranty);
        contract.StartDate.Should().Be(order.BtcDateFrom);
    }

    [Fact]
    public async Task Handle_ShouldReturn_EnumerableDictionary_WithContractIdAndIndex()
    {
        var orderId = Guid.NewGuid();
        var order = _fixture.Build<Order>()
            .With(x => x.Id, orderId)
            .Create();
        _dbContext.Setup(order);
        var product = _fixture.Build<Product>()
            .With(x => x.BtcProductTypeId, DbConst.Products.NomenclatureTypes.Main)
            .Do(x => x.BtcLeadProduct = _fixture.Build<Product>()
                .With(y => y.BtcFormatProductId, DbConst.Products.Formats.ElectronicVersion)
                .Do(u => u.BtcMainProduct2 = _fixture.Build<Product>()
                    .With(y => y.BtcMainProductTypeId, DbConst.Products.MainProductTypes.Periodicals)
                    .Create())
                .Create())
            .Create();
        _dbContext.Setup(product);
        var contract = _fixture.Build<Contract>()
            .With(x => x.EdlConsigneeAccountId, (Guid?)null)
            .With(x => x.BtcOrderId, order.Id)
            .With(x => x.BtcContractContractTypeId, DbConst.Contracts.Types.ElectronicProduct)
            .Create();
        _dbContext.Setup(contract);
        var orderProduct = _fixture.Build<OrderProduct>()
            .With(x => x.OrderId, orderId)
            .With(x => x.ProductId, product.Id)
            .With(x => x.ContractId, contract.Id)
            .With(x => x.BtcReceiverId, contract.BtcConsigneeId)
            .With(x => x.BtcReceiver2Id, (Guid?)null)
            .Create();
        _dbContext.Setup(orderProduct);

        var result = await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        result.Should().HaveCount(1)
            .And
            .OnlyContain(x => x.ContainsKey("ContractId") && x["ContractId"].Equals(contract.Id) &&
                x.ContainsKey("Index") && ((int)x["Index"]).In(Enumerable.Range(0, 17)));
    }

    [Fact]
    public async Task Handle_ShouldMerge_ContractsSubscribeWithoutDate()
    {
        var orderId = SetupData(
            DbConst.Products.NomenclatureTypes.Prepayment,
            product =>
            {
                product.BtcLeadProduct = new Product
                {
                    BtcFormatProductId = DbConst.Products.Formats.PrintedVersion,
                    BtcMainProduct2 = new Product
                    {
                        BtcMainProductTypeId = DbConst.Products.MainProductTypes.Periodicals
                    }
                };
            },
            order =>
            {
                order.Account!.BtcEnterpriseTypeId = DbConst.Accounts.EnterpriseTypes.Budget;
            });

        var result = await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        VerifyData(result, DbConst.Contracts.Types.Workshops, "Договір підписки без дат ", 0);
    }

    [Fact]
    public async Task Handle_ShouldMerge_ContractsSubscribe()
    {
        var orderId = SetupData(
            DbConst.Products.NomenclatureTypes.Prepayment,
            product =>
            {
                product.BtcLeadProduct = new Product
                {
                    BtcFormatProductId = DbConst.Products.Formats.PrintedVersion,
                    BtcMainProduct2 = new Product
                    {
                        BtcMainProductTypeId = DbConst.Products.MainProductTypes.Periodicals
                    }
                };
            });

        var result = await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        VerifyData(result, DbConst.Contracts.Types.Workshops, "Договір підписки ", 1);
    }

    [Fact]
    public async Task Handle_ShouldMerge_ContractsLicenseElectronic()
    {
        var orderId = SetupData(
            DbConst.Products.NomenclatureTypes.Main,
            product =>
            {
                product.BtcLeadProduct = new Product
                {
                    BtcFormatProductId = DbConst.Products.Formats.ElectronicVersion,
                    BtcMainProduct2 = new Product
                    {
                        BtcMainProductTypeId = DbConst.Products.MainProductTypes.Periodicals
                    }
                };
            });

        var result = await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        VerifyData(result, DbConst.Contracts.Types.ElectronicProduct, "Договір ліцензії ", 2);
    }

    [Fact]
    public async Task Handle_ShouldMerge_ContractsSubscribeWithoutDateElectronic()
    {
        var orderId = SetupData(
            DbConst.Products.NomenclatureTypes.Alternative,
            product =>
            {
                product.BtcLeadProduct = new Product
                {
                    BtcFormatProductId = DbConst.Products.Formats.ElectronicVersion,
                    BtcMainProduct2 = new Product
                    {
                        BtcMainProductTypeId = DbConst.Products.MainProductTypes.Periodicals
                    }
                };
            });

        var result = await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        VerifyData(result, DbConst.Contracts.Types.Workshops, "Договір підписки без дат ", 3);
    }

    [Fact]
    public async Task Handle_ShouldMerge_ContractsFavor()
    {
        var orderId = SetupData(
            DbConst.Products.NomenclatureTypes.AlternativeService,
            product =>
            {
                product.BtcLeadProduct = new Product
                {
                    BtcFormatProductId = DbConst.Products.Formats.ElectronicVersion,
                    BtcMainProduct2 = new Product
                    {
                        BtcMainProductTypeId = DbConst.Products.MainProductTypes.Periodicals
                    }
                };
            });

        var result = await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        VerifyData(result, DbConst.Contracts.Types.ServiceContract, "Договір послуги ", 4);
    }

    [Fact]
    public async Task Handle_ShouldMerge_ContractsLicenseHelpSystem()
    {
        var orderId = SetupData(
            DbConst.Products.NomenclatureTypes.Main,
            product =>
            {
                product.BtcLeadProduct = new Product
                {
                    BtcFormatProductId = DbConst.Products.Formats.ReferenceSystem,
                    BtcMainProduct2 = new Product
                    {
                        BtcMainProductTypeId = DbConst.Products.MainProductTypes.HelpSystems
                    }
                };
            });

        var result = await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        VerifyData(result, DbConst.Contracts.Types.ElectronicProduct, "Договір ліцензії ", 5);
    }

    [Fact]
    public async Task Handle_ShouldMerge_ContractsSubscribeWithoutDateHelpSystem()
    {
        var orderId = SetupData(
            DbConst.Products.NomenclatureTypes.Alternative,
            product =>
            {
                product.BtcLeadProduct = new Product
                {
                    BtcFormatProductId = DbConst.Products.Formats.ReferenceSystem,
                    BtcMainProduct2 = new Product
                    {
                        BtcMainProductTypeId = DbConst.Products.MainProductTypes.HelpSystems
                    }
                };
            });

        var result = await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        VerifyData(result, DbConst.Contracts.Types.Workshops, "Договір підписки без дат ", 6);
    }

    [Fact]
    public async Task Handle_ShouldMerge_ContractsFavorHelpSystem()
    {
        var orderId = SetupData(
            DbConst.Products.NomenclatureTypes.AlternativeService,
            product =>
            {
                product.BtcLeadProduct = new Product
                {
                    BtcFormatProductId = DbConst.Products.Formats.ReferenceSystem,
                    BtcMainProduct2 = new Product
                    {
                        BtcMainProductTypeId = DbConst.Products.MainProductTypes.HelpSystems
                    }
                };
            });

        var result = await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        VerifyData(result, DbConst.Contracts.Types.ServiceContract, "Договір послуги ", 7);
    }

    [Fact]
    public async Task Handle_ShouldMerge_ContractsRecordingSeminars()
    {
        var orderId = SetupData(
            DbConst.Products.NomenclatureTypes.SeminarServices,
            product =>
            {
                product.BtcLeadProduct = new Product
                {
                    BtcFormatProductId = DbConst.Products.Formats.OnlineSeminarRecording,
                    BtcMainProduct2 = new Product
                    {
                        BtcMainProductTypeId = DbConst.Products.MainProductTypes.Seminars
                    }
                };
            });

        var result = await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        VerifyData(result, DbConst.Contracts.Types.PrintedPeriodical, "Договір семінари запис ", 8);
    }

    [Fact]
    public async Task Handle_ShouldMerge_ContractsOnlineSeminars()
    {
        var orderId = SetupData(
            DbConst.Products.NomenclatureTypes.SeminarServices,
            product =>
            {
                product.BtcLeadProduct = new Product
                {
                    BtcFormatProductId = DbConst.Products.Formats.OnlineSeminar,
                    BtcMainProduct2 = new Product
                    {
                        BtcMainProductTypeId = DbConst.Products.MainProductTypes.Seminars
                    }
                };
            });

        var result = await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        VerifyData(result, DbConst.Contracts.Types.PrintedPeriodical, "Договір семінари онлайн ", 9);
    }

    [Fact]
    public async Task Handle_ShouldMerge_ContractsOfflineSeminarsAbroad()
    {
        var orderId = SetupData(
            DbConst.Products.NomenclatureTypes.SeminarServices,
            product =>
            {
                product.BtcLeadProduct = new Product
                {
                    BtcFormatProductId = DbConst.Products.Formats.OfflineSeminar,
                    BtcMainProduct2 = new Product
                    {
                        BtcMainProductTypeId = DbConst.Products.MainProductTypes.Seminars
                    }
                };
            });

        var result = await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        VerifyData(result, DbConst.Contracts.Types.PrintedPeriodical, "Договір семінари офлайн зарубіж ", 10);
    }

    [Fact]
    public async Task Handle_ShouldMerge_ContractsOfflineSeminarsUkraine()
    {
        var orderId = SetupData(
            DbConst.Products.NomenclatureTypes.SeminarServices,
            product =>
            {
                product.BtcLeadProduct = new Product
                {
                    BtcFormatProductId = DbConst.Products.Formats.OfflineSeminarUkraine,
                    BtcMainProduct2 = new Product
                    {
                        BtcMainProductTypeId = DbConst.Products.MainProductTypes.Seminars
                    }
                };
            });

        var result = await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        VerifyData(result, DbConst.Contracts.Types.PrintedPeriodical, "Договір семінари офлайн, Україна ", 11);
    }

    [Fact]
    public async Task Handle_ShouldMerge_ContractsOfflineSeminarsKyiv()
    {
        var orderId = SetupData(
            DbConst.Products.NomenclatureTypes.SeminarServices,
            product =>
            {
                product.BtcLeadProduct = new Product
                {
                    BtcFormatProductId = DbConst.Products.Formats.OfflineSeminarKyiv,
                    BtcMainProduct2 = new Product
                    {
                        BtcMainProductTypeId = DbConst.Products.MainProductTypes.Seminars
                    }
                };
            });

        var result = await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        VerifyData(result, DbConst.Contracts.Types.PrintedPeriodical, "Договір семінари офлайн, Київ ", 12);
    }

    [Fact]
    public async Task Handle_ShouldMerge_ContractsLicensePaymentInInstallments()
    {
        var orderId = SetupData(
            DbConst.Products.NomenclatureTypes.Main,
            product =>
            {
                product.BtcLeadProduct = new Product
                {
                    BtcFormatProductId = DbConst.Products.Formats.OnlineSchool,
                    BtcMainProduct2 = new Product
                    {
                        BtcMainProductTypeId = DbConst.Products.MainProductTypes.Schools
                    }
                };
            },
            order =>
            {
                order.BtcPaymentMethodId = DbConst.Payments.Methods.InstallmentPayment;
            });

        var result = await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        VerifyData(result, DbConst.Contracts.Types.ElectronicProduct, "Договір ліцензії оплата частинами ", 13);
    }

    [Fact]
    public async Task Handle_ShouldMerge_ContractsLicenseAdvance()
    {
        var orderId = SetupData(
            DbConst.Products.NomenclatureTypes.Main,
            product =>
            {
                product.BtcLeadProduct = new Product
                {
                    BtcFormatProductId = DbConst.Products.Formats.OnlineSchool,
                    BtcMainProduct2 = new Product
                    {
                        BtcMainProductTypeId = DbConst.Products.MainProductTypes.Schools
                    }
                };
            },
            order =>
            {
                order.BtcPaymentMethodId = DbConst.Payments.Methods.Advance;
            });

        var result = await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        VerifyData(result, DbConst.Contracts.Types.ElectronicProduct, "Договір ліцензії Авансова ", 14);
    }

    [Fact]
    public async Task Handle_ShouldMerge_ContractsLicensePostpaid()
    {
        var orderId = SetupData(
            DbConst.Products.NomenclatureTypes.Main,
            product =>
            {
                product.BtcLeadProduct = new Product
                {
                    BtcFormatProductId = DbConst.Products.Formats.OnlineSchool,
                    BtcMainProduct2 = new Product
                    {
                        BtcMainProductTypeId = DbConst.Products.MainProductTypes.Schools
                    }
                };
            },
            order =>
            {
                order.BtcPaymentMethodId = DbConst.Payments.Methods.Postpay;
            });

        var result = await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        VerifyData(result, DbConst.Contracts.Types.ElectronicProduct, "Договір ліцензії Постоплата ", 15);
    }

    [Fact]
    public async Task Handle_ShouldMerge_ContractsSchool()
    {
        var orderId = SetupData(
            DbConst.Products.NomenclatureTypes.SchoolServices,
            product =>
            {
                product.BtcLeadProduct = new Product
                {
                    BtcFormatProductId = DbConst.Products.Formats.OnlineSchool,
                    BtcMainProduct2 = new Product
                    {
                        BtcMainProductTypeId = DbConst.Products.MainProductTypes.Schools
                    }
                };
            });

        var result = await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        VerifyData(result, DbConst.Contracts.Types.ServiceContract, "Договір послуги ", 16);
    }

    [Fact]
    public async Task Handle_ShouldMerge_ContractsSchoolSeminars()
    {
        var orderId = SetupData(
            DbConst.Products.NomenclatureTypes.SeminarServices,
            product =>
            {
                product.BtcLeadProduct = new Product
                {
                    BtcFormatProductId = DbConst.Products.Formats.OnlineSchool,
                    BtcMainProduct2 = new Product
                    {
                        BtcMainProductTypeId = DbConst.Products.MainProductTypes.Schools
                    }
                };
            });

        var result = await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        VerifyData(result, DbConst.Contracts.Types.SchoolContract, "Договір школи-сенінару ", 17);
    }

    private Guid SetupData(
        Guid productTypeId,
        Action<Product> setupProduct,
        Action<Order>? setupOrder = null)
    {
        var orderId = Guid.NewGuid();
        var order = _fixture.Build<Order>()
            .With(x => x.Id, orderId)
            .Create();
        setupOrder?.Invoke(order);

        _dbContext.Setup(order);
        var product = _fixture.Build<Product>()
            .With(x => x.BtcProductTypeId, productTypeId)
            .Create();
        setupProduct.Invoke(product);
        _dbContext.Setup(product);

        var orderProduct = _fixture.Build<OrderProduct>()
            .With(x => x.OrderId, orderId)
            .With(x => x.ProductId, product.Id)
            .With(x => x.ContractId, (Guid?)null)
            .Create();
        _dbContext.Setup(orderProduct);
        return orderId;
    }

    private void VerifyData(
        IEnumerable<IDictionary<string, object>> data,
        Guid contractTypeId,
        string printName,
        int index)
    {
        var contract = _dbContext.Contracts.First();
        contract.BtcPrintContract.Should().StartWith(printName);
        contract.BtcContractContractTypeId.Should().Be(contractTypeId);
        data.Should().HaveCount(1)
            .And
            .OnlyContain(x => x.ContainsKey("Index") && x["Index"].Equals(index));
    }

    [Fact]
    public async Task Handle_ShouldNotCreate_NewContract_WhenFoundContract_ByConsigneeContact()
    {
        var orderId = Guid.NewGuid();
        var order = _fixture.Build<Order>()
            .With(x => x.Id, orderId)
            .Create();
        _dbContext.Setup(order);
        var product = _fixture.Build<Product>()
            .With(x => x.BtcProductTypeId, DbConst.Products.NomenclatureTypes.Main)
            .Do(x => x.BtcLeadProduct = _fixture.Build<Product>()
                .With(y => y.BtcFormatProductId, DbConst.Products.Formats.ElectronicVersion)
                .Do(u => u.BtcMainProduct2 = _fixture.Build<Product>()
                    .With(y => y.BtcMainProductTypeId, DbConst.Products.MainProductTypes.Periodicals)
                    .Create())
                .Create())
            .Create();
        _dbContext.Setup(product);
        var contract = _fixture.Build<Contract>()
            .With(x => x.BtcOrderId, orderId)
            .With(x => x.EdlConsigneeAccountId, (Guid?)null)
            .With(x => x.BtcContractContractTypeId, DbConst.Contracts.Types.ElectronicProduct)
            .Create();
        _dbContext.Setup(contract);
        var orderProduct = _fixture.Build<OrderProduct>()
            .With(x => x.OrderId, orderId)
            .With(x => x.ProductId, product.Id)
            .With(x => x.ContractId, contract.Id)
            .With(x => x.BtcReceiverId, contract.BtcConsigneeId)
            .With(x => x.BtcReceiver2Id, (Guid?)null)
            .Create();
        _dbContext.Setup(orderProduct);

        await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        var contracts = await _dbContext.Contracts.ToListAsync();
        contracts.Should().OnlyContain(x => x.Id == orderProduct.ContractId &&
            contract.BtcConsigneeId == orderProduct.BtcReceiverId &&
            contract.EdlConsigneeAccountId == null);
    }

    [Fact]
    public async Task Handle_ShouldNotCreate_NewContract_WhenFoundContract_ByConsigneeAccount()
    {
        var orderId = Guid.NewGuid();
        var order = _fixture.Build<Order>()
            .With(x => x.Id, orderId)
            .Create();
        _dbContext.Setup(order);
        var product = _fixture.Build<Product>()
            .With(x => x.BtcProductTypeId, DbConst.Products.NomenclatureTypes.Main)
            .Do(x => x.BtcLeadProduct = _fixture.Build<Product>()
                .With(y => y.BtcFormatProductId, DbConst.Products.Formats.ElectronicVersion)
                .Do(u => u.BtcMainProduct2 = _fixture.Build<Product>()
                    .With(y => y.BtcMainProductTypeId, DbConst.Products.MainProductTypes.Periodicals)
                    .Create())
                .Create())
            .Create();
        _dbContext.Setup(product);
        var contract = _fixture.Build<Contract>()
            .With(x => x.BtcOrderId, orderId)
            .With(x => x.BtcConsigneeId, (Guid?)null)
            .With(x => x.BtcContractContractTypeId, DbConst.Contracts.Types.ElectronicProduct)
            .Create();
        _dbContext.Setup(contract);
        var orderProduct = _fixture.Build<OrderProduct>()
            .With(x => x.OrderId, orderId)
            .With(x => x.ProductId, product.Id)
            .With(x => x.ContractId, contract.Id)
            .With(x => x.BtcReceiver2Id, contract.EdlConsigneeAccountId)
            .With(x => x.BtcReceiverId, (Guid?)null)
            .Create();
        _dbContext.Setup(orderProduct);

        await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        var contracts = await _dbContext.Contracts.ToListAsync();
        contracts.Should().OnlyContain(x => x.Id == orderProduct.ContractId &&
            contract.EdlConsigneeAccountId == orderProduct.BtcReceiver2Id &&
            contract.BtcConsigneeId == null);
    }

    [Fact]
    public async Task Handle_ShouldNotCreate_NewContract_WhenFoundContract_ByContact()
    {
        var orderId = Guid.NewGuid();
        var order = _fixture.Build<Order>()
            .With(x => x.Id, orderId)
            .Create();
        _dbContext.Setup(order);
        var product = _fixture.Build<Product>()
            .With(x => x.BtcProductTypeId, DbConst.Products.NomenclatureTypes.Main)
            .Do(x => x.BtcLeadProduct = _fixture.Build<Product>()
                .With(y => y.BtcFormatProductId, DbConst.Products.Formats.ElectronicVersion)
                .Do(u => u.BtcMainProduct2 = _fixture.Build<Product>()
                    .With(y => y.BtcMainProductTypeId, DbConst.Products.MainProductTypes.Periodicals)
                    .Create())
                .Create())
            .Create();
        _dbContext.Setup(product);
        var contract = _fixture.Build<Contract>()
            .With(x => x.BtcOrderId, orderId)
            .With(x => x.BtcConsigneeId, order.ContactId)
            .With(x => x.EdlConsigneeAccountId, (Guid?)null)
            .With(x => x.BtcContractContractTypeId, DbConst.Contracts.Types.ElectronicProduct)
            .Create();
        _dbContext.Setup(contract);
        var orderProduct = _fixture.Build<OrderProduct>()
            .With(x => x.OrderId, orderId)
            .With(x => x.ProductId, product.Id)
            .With(x => x.ContractId, contract.Id)
            .With(x => x.BtcContactId, contract.BtcConsigneeId)
            .With(x => x.BtcReceiverId, (Guid?)null)
            .With(x => x.BtcReceiver2Id, (Guid?)null)
            .Create();
        _dbContext.Setup(orderProduct);

        await _sut.Handle(new MergeContractsFromOrderCommand(orderId), CancellationToken.None);

        var contracts = await _dbContext.Contracts.ToListAsync();
        contracts.Should().OnlyContain(x => x.Id == orderProduct.ContractId &&
            contract.BtcConsigneeId == orderProduct.BtcContactId &&
            contract.EdlConsigneeAccountId == null);
    }
}
