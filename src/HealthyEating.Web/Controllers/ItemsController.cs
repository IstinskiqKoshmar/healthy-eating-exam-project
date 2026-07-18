using HealthyEating.Core.Models;
using HealthyEating.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HealthyEating.Web.Controllers;

public class ItemsController(HealthyEatingDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.CatalogItems.Include(x => x.Category).Include(x => x.TopicGroup).OrderBy(x => x.Title).ToListAsync());

    public async Task<IActionResult> Details(int id)
    {
        var item = await db.CatalogItems.Include(x => x.Category).Include(x => x.TopicGroup).Include(x => x.Reviews).FirstOrDefaultAsync(x => x.Id == id);
        return item is null ? NotFound() : View(item);
    }

    public async Task<IActionResult> Create()
    {
        await LoadSelectLists();
        return View(new CatalogItem { Rating = 4.5, IsFeatured = true, IsAccessible = true, Tag = "Здравословно хранене" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CatalogItem item)
    {
        if (!ModelState.IsValid) { await LoadSelectLists(); return View(item); }
        db.CatalogItems.Add(item);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.CatalogItems.FindAsync(id);
        if (item is null) return NotFound();
        await LoadSelectLists();
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CatalogItem item)
    {
        if (id != item.Id) return NotFound();
        if (!ModelState.IsValid) { await LoadSelectLists(); return View(item); }
        db.CatalogItems.Update(item);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.CatalogItems.Include(x => x.Category).Include(x => x.TopicGroup).FirstOrDefaultAsync(x => x.Id == id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await db.CatalogItems.FindAsync(id);
        if (item is not null) { db.CatalogItems.Remove(item); await db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadSelectLists()
    {
        ViewBag.Categories = new SelectList(await db.Categories.OrderBy(x => x.Name).ToListAsync(), "Id", "Name");
        ViewBag.TopicGroups = new SelectList(await db.TopicGroups.OrderBy(x => x.Name).ToListAsync(), "Id", "Name");
        ViewBag.ValueLabel = "Калории";
    }
}
