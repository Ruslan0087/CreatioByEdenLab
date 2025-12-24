namespace Expertus.Creatio.Data.Lots;

public record GetActiveLotsPagingMetaDataResult
{
    public int Page { get; set; }
    public int PerPage { get; set; }
    public int? NextPage { get; set; }
    public int? PrevPage { get; set; }
}
