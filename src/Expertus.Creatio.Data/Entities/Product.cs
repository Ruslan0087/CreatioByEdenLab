namespace Expertus.Creatio.Data.Entities;

public partial record Product
{
    public ICollection<Product> MainProducts { get; set; } = null!;

    public void SetOnlineStoreCode(int code)
    {
        EdlOnlineStoreCode = code;
    }

    public void SetBtcNomenclatureCode(string code)
    {
        BtcNomenclatureCode = code;
    }

    public bool IsSeminarType() => BtcProductTypeId == DbConst.Products.NomenclatureTypes.SeminarServices;

    public bool IsSeminarFormat() =>
        BtcFormatProductId == DbConst.Products.Formats.OnlineSeminar ||
        BtcFormatProductId == DbConst.Products.Formats.OnlineSeminarRecording ||
        BtcFormatProductId == DbConst.Products.Formats.OfflineSeminar ||
        BtcFormatProductId == DbConst.Products.Formats.OfflineSeminarKyiv ||
        BtcFormatProductId == DbConst.Products.Formats.OfflineSeminarUkraine;
}
