using HealthyEating.Core.Models;
using HealthyEating.Data;
using HealthyEating.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HealthyEating.Web.Controllers;

public class SavedPlansController(HealthyEatingDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.SavedPlans.Include(x => x.CatalogItem).ThenInclude(x => x.TopicGroup).OrderBy(x => x.PlannedDate).ToListAsync());

    public async Task<IActionResult> Details(int id)
    {
        var plan = await db.SavedPlans.Include(x => x.CatalogItem).ThenInclude(x => x.Category).Include(x => x.CatalogItem).ThenInclude(x => x.TopicGroup).FirstOrDefaultAsync(x => x.Id == id);
        return plan is null ? NotFound() : View(plan);
    }

    public async Task<IActionResult> Add(int catalogItemId)
    {
        var item = await db.CatalogItems.Include(x => x.Category).Include(x => x.TopicGroup).FirstOrDefaultAsync(x => x.Id == catalogItemId);
        return item is null ? NotFound() : View(new SaveItemViewModel { CatalogItemId = item.Id, CatalogItem = item });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(SaveItemViewModel request)
    {
        var item = await db.CatalogItems.Include(x => x.Category).Include(x => x.TopicGroup).FirstOrDefaultAsync(x => x.Id == request.CatalogItemId);
        if (item is null) return NotFound();
        if (!ModelState.IsValid) { request.CatalogItem = item; return View(request); }
        var plan = new SavedPlan { PlanCode = $"PL-{DateTime.Now:HHmmss}", CatalogItemId = item.Id, VisitorName = request.VisitorName, Email = request.Email, PlannedDate = request.PlannedDate, Status = "Планирано", Notes = request.Notes, CreatedOn = DateTime.Now };
        db.SavedPlans.Add(plan);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Confirmation), new { id = plan.Id });
    }

    public async Task<IActionResult> Confirmation(int id)
    {
        var plan = await db.SavedPlans.Include(x => x.CatalogItem).FirstOrDefaultAsync(x => x.Id == id);
        return plan is null ? NotFound() : View(plan);
    }

    public async Task<IActionResult> Create()
    {
        await LoadSelectLists();
        return View(new SavedPlan { PlannedDate = DateTime.Today.AddDays(7), Status = "Планирано" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SavedPlan plan)
    {
        if (string.IsNullOrWhiteSpace(plan.PlanCode)) plan.PlanCode = $"PL-{DateTime.Now:HHmmss}";
        if (!ModelState.IsValid) { await LoadSelectLists(); return View(plan); }
        db.SavedPlans.Add(plan);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var plan = await db.SavedPlans.Include(x => x.CatalogItem).FirstOrDefaultAsync(x => x.Id == id);
        return plan is null ? NotFound() : View(plan);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var plan = await db.SavedPlans.FindAsync(id);
        if (plan is not null) { db.SavedPlans.Remove(plan); await db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadSelectLists() => ViewBag.CatalogItems = new SelectList(await db.CatalogItems.OrderBy(x => x.Title).ToListAsync(), "Id", "Title");
}
