#nullable enable
namespace Expertus.Creatio.Data.Entities;

[System.ComponentModel.DataAnnotations.Schema.Table("print_form_document_types")]
public partial record PrintFormDocumentType : BaseEmptyEntity
{
    public Guid DocumentTypeId { get; set; }
    public Guid SysModuleReportId { get; set; }
    public DocumentType? DocumentType { get; set; }
    public SysModuleReport? SysModuleReport { get; set; }
}
#nullable disable
