using HealthyEating.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HealthyEating.Web.Controllers;

public class CategoriesController(HealthyEatingDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Categories.Include(x => x.CatalogItems).OrderBy(x => x.Name).ToListAsync());
}
