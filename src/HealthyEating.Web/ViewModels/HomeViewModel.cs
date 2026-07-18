using HealthyEating.Core.Models;

namespace HealthyEating.Web.ViewModels;

public class HomeViewModel
{
    public IReadOnlyList<Category> Categories { get; set; } = [];
    public IReadOnlyList<TopicGroup> TopicGroups { get; set; } = [];
    public IReadOnlyList<CatalogItem> FeaturedItems { get; set; } = [];
    public int ItemCount { get; set; }
    public int SavedCount { get; set; }
}

public class SearchResultsViewModel
{
    public string Query { get; set; } = string.Empty;
    public int? CategoryId { get; set; }
    public int? TopicGroupId { get; set; }
    public string Sort { get; set; } = "rating";
    public bool FeaturedOnly { get; set; }
    public IReadOnlyList<Category> Categories { get; set; } = [];
    public IReadOnlyList<TopicGroup> TopicGroups { get; set; } = [];
    public IReadOnlyList<CatalogItem> Items { get; set; } = [];
}

public class SaveItemViewModel
{
    public int CatalogItemId { get; set; }
    public CatalogItem CatalogItem { get; set; } = null!;
    public string VisitorName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime PlannedDate { get; set; } = DateTime.Today.AddDays(7);
    public string Notes { get; set; } = "Записано от страницата с детайли.";
}
