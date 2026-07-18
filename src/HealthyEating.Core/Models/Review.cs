using System.ComponentModel.DataAnnotations;

namespace HealthyEating.Core.Models;

public class Review
{
    [Required] public int Id { get; set; }
    [Required] public int CatalogItemId { get; set; }
    [Required] public CatalogItem CatalogItem { get; set; } = null!;
    [Required, StringLength(80)] public string AuthorName { get; set; } = string.Empty;
    [Required, Range(1, 5)] public int Rating { get; set; }
    [Required, StringLength(500)] public string Comment { get; set; } = string.Empty;
    [Required] public DateTime CreatedOn { get; set; } = DateTime.Now;
}
