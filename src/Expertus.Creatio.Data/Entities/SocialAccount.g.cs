#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record SocialAccount : BaseEntityNotes
{
    public string? Login { get; set; }
    public bool Public { get; set; }
    public string AccessToken { get; set; } = null!;
    public string? AccessSecretToken { get; set; }
    public string ConsumerKey { get; set; } = null!;
    public Guid TypeId { get; set; }
    public Guid? UserId { get; set; }
    public string SocialId { get; set; } = null!;
    public bool IsExpired { get; set; }
    public string Name { get; set; } = null!;
    public CommunicationType? Type { get; set; }
    public SysAdminUnit? User { get; set; }

    public override string ToString() => Login!;
}
#nullable disable
