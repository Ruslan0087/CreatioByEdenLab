#nullable enable
namespace Expertus.Creatio.Data.Entities;

[System.ComponentModel.DataAnnotations.Schema.Table("base_empty_entity")]
public partial record BaseEmptyEntity : Edenlab.Creatio.EntityFramework.Models.IEntity
{
    public Guid Id { get; set; }
}
#nullable disable
