using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using Edenlab.Creatio.Abstractions;
using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Expertus.Creatio.Infrastructure.Persistence;
using System;
using System.Linq;
using System.Threading;
using Terrasoft.Core.Configuration;
using Terrasoft.Core.DB;

namespace Expertus.Creatio.Infrastructure.Repositories;

public class LotsRepository : ILotsRepository
{
    private readonly ExpertusDbContext _dbContext;
    private readonly IDateTimeService _dateTimeService;
    private readonly IUserContext _userContext;

    public LotsRepository(
        ExpertusDbContext dbContext,
        IDateTimeService dateTimeService,
        IUserContext userContext)
    {
        _dbContext = dbContext;
        _dateTimeService = dateTimeService;
        _userContext = userContext;
    }

    public async Task<IEnumerable<BtcLot>> GetActiveLotsAsync(int skipRecordsCount, int takeRecordsCount)
    {
        using var dbConnection = await _dbContext.Database.GetDbConnectionAsync();

        const string sql =
            """
                WITH lots AS (
                    SELECT
                        lot."Id",
                        lot."BtcLotName",
                        lot."BtcLotSumWithDiscount",
                        lot."BtcLotSum",
                        lot."BtcCoolShop",
                        lot."BtcSubscribeShop",
                        lot."BtcActionTypeId",
                        lot."BtcLotTypeId",
                        lot."BtcLotTerm1",
                        lot."BtcLotTerm2",
                        lot."BtcLotStartDateSales",
                        lot."BtcLotFinishDateSales",
                        lot."BtcLotShopId",
                        lot."OnlineStoreCode"
                    FROM
                        "BtcLot" lot
                    WHERE lot."BtcLotTerm1" <= @currentDate AND lot."BtcLotTerm2" >= @currentDate
                        AND (lot."BtcLotTypeId" = @btcLotType1 OR lot."BtcLotTypeId" = @btcLotType2)
                        AND (lot."BtcCoolShop" = true OR lot."BtcSubscribeShop" = true)
                        AND lot."BtcArchival" = false
                        AND lot."BtcOrderStageId" = @btcOrderStage
                    ORDER BY
                        lot."Id" ASC NULLS FIRST OFFSET @skipRecordsCount ROWS FETCH NEXT @takeRecordsCount ROWS ONLY
                )
                SELECT
                    lots."Id",
                    lots."BtcLotName",
                    lots."BtcLotSumWithDiscount",
                    lots."BtcLotSum",
                    lots."BtcCoolShop",
                    lots."BtcSubscribeShop",
                    lots."BtcActionTypeId",
                    lots."BtcLotTypeId",
                    lots."BtcLotTerm1",
                    lots."BtcLotTerm2",
                    lots."BtcLotStartDateSales",
                    lots."BtcLotFinishDateSales",
                    lots."BtcLotShopId",
                    lots."OnlineStoreCode",
                    lotShops."Id",
                    lotShops."Name",
                    productInLots."Id",
                    productInLots."BtcName",
                    productInLots."BtcPriceWithPDV",
                    productInLots."BtcOldPrice",
                    productInLots."BtcSumPDV",
                    productInLots."BtcNomenclatureId",
                    products."Id",
                    COALESCE(productsLcz."Name", products."Name") AS "Name",
                    products."BtcLeadProductId",
                    products."EdlOnlineStoreCode"
                FROM lots
                LEFT JOIN "BtcMainDial" productInLots ON productInLots."BtcLotVNaboreId" = lots."Id"
                LEFT JOIN "Product" products ON products."Id" = productInLots."BtcNomenclatureId"
                LEFT JOIN "SysProductLcz" productsLcz ON products."Id" = productsLcz."RecordId"
                    AND productsLcz."SysCultureId" = @culture
                LEFT JOIN "BtcCellInTheStore" lotShops ON lotShops."Id" = lots."BtcLotShopId"
            """;

        var parameters = new
        {
            currentDate = _dateTimeService.UtcNow.Date,
            btcLotType1 = DbConst.Lots.Types.BasePrice,
            btcLotType2 = DbConst.Lots.Types.PromotionalPrice,
            btcOrderStage = DbConst.Prescripts.Stages.Approved,
            culture = DbConst.SysCultures.UA,
            skipRecordsCount,
            takeRecordsCount
        };

        var lotDictionary = new Dictionary<Guid, BtcLot>();
        var rawData = await dbConnection.QueryAsync<BtcLot, BtcCellInTheStore, BtcMainDial, Product, BtcLot>(
            sql,
            (lot, shop, mainDial, product) =>
            {
                BtcLot cachedLot;

                if (!lotDictionary.TryGetValue(lot.Id, out cachedLot))
                {
                    lot.MainDials ??= new List<BtcMainDial>();
                    lotDictionary.Add(lot.Id, lot);
                    cachedLot = lot;
                }

                cachedLot.BtcLotShop = shop;

                if (mainDial is not null)
                {
                    mainDial.BtcNomenclature = product;
                    cachedLot.MainDials.Add(mainDial);
                }

                return cachedLot;
            },
            parameters,
            splitOn: "Id,Id,Id");
        return rawData.GroupBy(x => x.Id).Select(x => x.First());
    }

    public async Task GrantLotReadRightsAsync(Guid lotId, IEnumerable<Guid> sysAdminUnitIds, CancellationToken cancellationToken = default)
    {
        var insert = new Insert(_userContext.Connection).Into("SysBtcLotRight");
        foreach (var sysAdminUnitId in sysAdminUnitIds)
        {
            insert.Values()
                .Set("RecordId", Column.Parameter(lotId))
                .Set("SysAdminUnitId", Column.Parameter(sysAdminUnitId))
                .Set("Operation", Column.Parameter(EntitySchemaRecordRightOperation.Read))
                .Set("RightLevel", Column.Parameter(EntitySchemaRecordRightLevel.Allow));
        }

        var sql = insert.GetSqlText();
        var parameters = insert.Parameters.ToDictionary(x => x.Name, y => y.Value);
        using var connection = await _dbContext.Database.GetDbConnectionAsync();
        await connection.ExecuteAsync(new CommandDefinition(sql, parameters, cancellationToken: cancellationToken));
    }

    public async Task RevokeLotRightsAsync(Guid lotId, IEnumerable<Guid> skipSysAdminUnitIds, CancellationToken cancellationToken = default)
    {
        using var connection = await _dbContext.Database.GetDbConnectionAsync();
        var delete = new Delete(_userContext.Connection)
            .From("SysBtcLotRight")
            .Where("RecordId")
                .IsEqual(Column.Parameter(lotId))
            .And("SysAdminUnitId")
                .Not().In(skipSysAdminUnitIds.Select(x => new QueryParameter(x)).ToList());
        var sql = delete.GetSqlText();
        var parameters = delete.Parameters.ToDictionary(x => x.Name, y => y.Value);
        await connection.ExecuteAsync(new CommandDefinition(sql, parameters, cancellationToken: cancellationToken));
    }
}
