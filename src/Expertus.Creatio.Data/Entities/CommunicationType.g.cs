#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record CommunicationType : BaseImageLookup
{
    public string? HyperlinkTemplate { get; set; }
    public bool UseforAccounts { get; set; }
    public bool UseforContacts { get; set; }
    public string? BtcGuid1C { get; set; }
    public string? BtcType1C { get; set; }
    public string? BtcCommunicationTypeIn1C { get; set; }
    public string? BtcCode1C { get; set; }
    public Guid? ImageLinkId { get; set; }
    public string? DisplayFormat { get; set; }
    public SysImage? ImageLink { get; set; }

    public override string ToString() => Name;
}
#nullable disable
