using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Core.Features.Id3.Lots.Models;
using Expertus.Creatio.Core.Features.Id3.Lots.Queries;
using Expertus.Creatio.Data.Contracts;
using Expertus.Creatio.Data.Lots;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Id3.Lots.Handlers;

public class GetActiveLotsHandler : IRequestHandler<GetActiveLotsQuery, GetActiveLotsResult>
{
    private readonly ILotsRepository _lotsRepository;

    public GetActiveLotsHandler(
        ILotsRepository lotsRepository)
    {
        _lotsRepository = lotsRepository;
    }

    public async Task<GetActiveLotsResult> Handle(GetActiveLotsQuery request, CancellationToken cancellationToken)
    {
        var skipRecordsCount = (request.Page - 1) * request.PerPage;
        var takeRecordsCount = request.PerPage + 1;
        var lots = (await _lotsRepository.GetActiveLotsAsync(skipRecordsCount, takeRecordsCount)).ToList();

        var data = lots.Take(request.PerPage).Select(x => new GetActiveLotsDataResult
        {
            Id = x.Id,
            Code = x.OnlineStoreCode,
            Name = x.BtcLotName,
            ShopCell = x.BtcLotShop?.Name,
            SumWithDiscount = x.BtcLotSumWithDiscount,
            Sum = x.BtcLotSum,
            StartDate = GetId3Date(x.BtcLotTerm1),
            EndDate = GetId3Date(x.BtcLotTerm2),
            StartDateUAC = GetId3Date(x.BtcLotStartDateSales),
            EndDateUAC = GetId3Date(x.BtcLotFinishDateSales),
            IsGift = x.GetIsGift(),
            ForShopCool = x.BtcCoolShop,
            ForShopSubscribe = x.BtcSubscribeShop,
            IsPromoPrice = x.GetIsPromoPrice(),
            Products = x.MainDials.Select(y => new GetActiveLotProductResult
            {
                Id = y.BtcNomenclature?.Id,
                Code = y.BtcNomenclature?.EdlOnlineStoreCode,
                Name = y.BtcNomenclature?.Name,
                PriceBase = y.BtcOldPrice,
                VAT = y.BtcSumPDV,
                PriceVAT = y.BtcPriceWithPDV,
                ParentGuid = y.BtcNomenclature?.BtcLeadProductId
            })
        });

        var response = new GetActiveLotsResult
        {
            Data = data,
            Meta = new GetActiveLotsPagingMetaDataResult
            {
                Page = request.Page,
                PerPage = request.PerPage,
                NextPage = lots.Count > request.PerPage ? request.Page + 1 : null,
                PrevPage = request.Page > 1 ? request.Page - 1 : null
            }
        };

        return response;
    }

    private string GetId3Date(DateTime? value)
    {
        return value.HasValue
            ? value.Value.ToString("dd-MM-yyyy hh:mm:ss")
            : string.Empty;
    }
}
