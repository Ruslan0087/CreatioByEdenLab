#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record SocialMessage : BaseEntity
{
    public Guid? EntitySchemaUId { get; set; }
    public Guid? EntityId { get; set; }
    public string? Message { get; set; }
    public Guid? ParentId { get; set; }
    public int LikeCount { get; set; }
    public int CommentCount { get; set; }
    public DateTime? LastActionOn { get; set; }
    public int UserAccess { get; set; }
    public int ExternalCommentCount { get; set; }
    public SocialMessage? Parent { get; set; }

    public override string ToString() => Message!;
}
#nullable disable
