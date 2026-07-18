using System.ComponentModel.DataAnnotations;

namespace HealthyEating.Core.Models;

public class Category
{
    [Required] public int Id { get; set; }
    [Required, StringLength(80)] public string Name { get; set; } = string.Empty;
    [Required, StringLength(300)] public string Description { get; set; } = string.Empty;
    [Required, StringLength(30)] public string Icon { get; set; } = "★";
    [Required] public bool IsActive { get; set; } = true;
    public ICollection<CatalogItem> CatalogItems { get; set; } = new List<CatalogItem>();
}
