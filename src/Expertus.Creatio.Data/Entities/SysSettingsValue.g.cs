#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record SysSettingsValue : BaseEntity
{
    public Guid SysSettingsId { get; set; }
    public Guid? SysAdminUnitId { get; set; }
    public bool IsDef { get; set; }
    public string? TextValue { get; set; }
    public int IntegerValue { get; set; }
    public decimal FloatValue { get; set; }
    public bool BooleanValue { get; set; }
    public DateTime? DateTimeValue { get; set; }
    public Guid? GuidValue { get; set; }
    public byte[]? BinaryValue { get; set; }
    public int Position { get; set; }
    public SysSettings? SysSettings { get; set; }
    public SysAdminUnit? SysAdminUnit { get; set; }
}
#nullable disable
