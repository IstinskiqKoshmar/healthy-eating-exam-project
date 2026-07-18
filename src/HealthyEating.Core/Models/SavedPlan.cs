using System.ComponentModel.DataAnnotations;

namespace HealthyEating.Core.Models;

public class SavedPlan
{
    [Required] public int Id { get; set; }
    [Required, StringLength(20)] public string PlanCode { get; set; } = string.Empty;
    [Required] public int CatalogItemId { get; set; }
    [Required] public CatalogItem CatalogItem { get; set; } = null!;
    [Required, StringLength(80)] public string VisitorName { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(100)] public string Email { get; set; } = string.Empty;
    [Required] public DateTime PlannedDate { get; set; } = DateTime.Today.AddDays(7);
    [Required, StringLength(30)] public string Status { get; set; } = "Планирано";
    [Required, StringLength(500)] public string Notes { get; set; } = string.Empty;
    [Required] public DateTime CreatedOn { get; set; } = DateTime.Now;
}
