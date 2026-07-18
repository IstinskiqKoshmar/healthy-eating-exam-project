using System.ComponentModel.DataAnnotations;

namespace HealthyEating.Core.Models;

public class CatalogItem
{
    [Required] public int Id { get; set; }
    [Required, StringLength(120)] public string Title { get; set; } = string.Empty;
    [Required] public int CategoryId { get; set; }
    [Required] public Category Category { get; set; } = null!;
    [Required] public int TopicGroupId { get; set; }
    [Required] public TopicGroup TopicGroup { get; set; } = null!;
    [Required, StringLength(220)] public string ShortDescription { get; set; } = string.Empty;
    [Required, StringLength(1200)] public string Details { get; set; } = string.Empty;
    [Required, StringLength(180)] public string MainInfo { get; set; } = string.Empty;
    [Required, StringLength(180)] public string SecondaryInfo { get; set; } = string.Empty;
    [Required, Range(0, 100000)] public decimal NumericValue { get; set; }
    [Required, Range(1, 5)] public double Rating { get; set; } = 4.5;
    [Required] public bool IsFeatured { get; set; } = true;
    [Required] public bool IsAccessible { get; set; } = true;
    [Required, StringLength(80)] public string Tag { get; set; } = string.Empty;
    public ICollection<SavedPlan> SavedPlans { get; set; } = new List<SavedPlan>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
