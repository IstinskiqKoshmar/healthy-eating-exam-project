using System.ComponentModel.DataAnnotations;

namespace HealthyEating.Core.Models;

public class TopicGroup
{
    [Required] public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
    [Required, StringLength(300)] public string Description { get; set; } = string.Empty;
    [Required, StringLength(80)] public string Focus { get; set; } = string.Empty;
    [Required] public bool IsActive { get; set; } = true;
    public ICollection<CatalogItem> CatalogItems { get; set; } = new List<CatalogItem>();
}
