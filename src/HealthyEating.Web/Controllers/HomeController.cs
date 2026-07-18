using HealthyEating.Data;
using HealthyEating.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HealthyEating.Web.Controllers;

public class HomeController(HealthyEatingDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(new HomeViewModel
        {
            Categories = await db.Categories.OrderBy(x => x.Name).ToListAsync(),
            TopicGroups = await db.TopicGroups.OrderBy(x => x.Name).ToListAsync(),
            FeaturedItems = await db.CatalogItems.Include(x => x.Category).Include(x => x.TopicGroup).OrderByDescending(x => x.Rating).Take(6).ToListAsync(),
            ItemCount = await db.CatalogItems.CountAsync(),
            SavedCount = await db.SavedPlans.CountAsync()
        });
    }

    public async Task<IActionResult> Search(string query = "", int? categoryId = null, int? topicGroupId = null, string sort = "rating", bool featuredOnly = false)
    {
        var data = db.CatalogItems.Include(x => x.Category).Include(x => x.TopicGroup).AsQueryable();
        if (!string.IsNullOrWhiteSpace(query))
        {
            var q = query.Trim();
            data = data.Where(x => x.Title.Contains(q) || x.ShortDescription.Contains(q) || x.Details.Contains(q) || x.MainInfo.Contains(q) || x.Category.Name.Contains(q) || x.TopicGroup.Name.Contains(q));
        }
        if (categoryId.HasValue) data = data.Where(x => x.CategoryId == categoryId);
        if (topicGroupId.HasValue) data = data.Where(x => x.TopicGroupId == topicGroupId);
        if (featuredOnly) data = data.Where(x => x.IsFeatured);
        data = sort switch
        {
            "name" => data.OrderBy(x => x.Title),
            "value" => data.OrderBy(x => x.NumericValue),
            _ => data.OrderByDescending(x => x.Rating)
        };
        return View("SearchResults", new SearchResultsViewModel
        {
            Query = query, CategoryId = categoryId, TopicGroupId = topicGroupId, Sort = sort, FeaturedOnly = featuredOnly,
            Categories = await db.Categories.OrderBy(x => x.Name).ToListAsync(),
            TopicGroups = await db.TopicGroups.OrderBy(x => x.Name).ToListAsync(),
            Items = await data.ToListAsync()
        });
    }

    public IActionResult Error() => View();
}
