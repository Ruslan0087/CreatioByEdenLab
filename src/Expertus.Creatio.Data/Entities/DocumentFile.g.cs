#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record DocumentFile : File
{
    public Guid DocumentId { get; set; }
    public Guid? EdlFileExtensionId { get; set; }
    public Document? Document { get; set; }
    public FileExtension? EdlFileExtension { get; set; }

    public override string ToString() => Name;
}
#nullable disable
