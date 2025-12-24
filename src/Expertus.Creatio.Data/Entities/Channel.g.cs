#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record Channel : BaseEntity
{
    public string? Name { get; set; }
    public Guid? ProviderId { get; set; }
    public Guid? MsgSettingsId { get; set; }
    public Guid? ChatQueueId { get; set; }
    public string? Source { get; set; }
    public bool IsActive { get; set; }
    public Guid? LanguageId { get; set; }
    public ChannelProvider? Provider { get; set; }
    public ChatQueue? ChatQueue { get; set; }
    public SysLanguage? Language { get; set; }

    public override string ToString() => Name!;
}
#nullable disable
