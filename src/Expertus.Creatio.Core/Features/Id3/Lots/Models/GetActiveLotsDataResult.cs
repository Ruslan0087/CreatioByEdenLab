using Expertus.Creatio.Data.Contracts;
using System;
using System.Collections.Generic;

namespace Expertus.Creatio.Core.Features.Id3.Lots.Models;

public record GetActiveLotsDataResult
{
    public Guid Id { get; set; }
    public int Code { get; set; }
    public string? Name { get; set; }
    public string? ShopCell { get; set; }
    public decimal SumWithDiscount { get; set; }
    public decimal Sum { get; set; }
    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
    public string? StartDateUAC { get; set; }
    public string? EndDateUAC { get; set; }
    public bool IsGift { get; set; }
    public bool ForShopCool { get; set; }
    public bool ForShopSubscribe { get; set; }
    public bool IsPromoPrice { get; set; }
    public IEnumerable<GetActiveLotProductResult>? Products { get; set; }
}
