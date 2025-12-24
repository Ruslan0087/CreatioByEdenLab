using System;

namespace Expertus.Creatio.Data.Contracts;

public record GetActiveLotProductResult
{
    public Guid? Id { get; set; }
    public int? Code { get; set; }
    public string? Name { get; set; }
    public decimal PriceVAT { get; set; }
    public decimal PriceBase { get; set; }
    public decimal VAT { get; set; }
    public Guid? ParentGuid { get; set; }
}
