using HealthyEating.Core.Models;
using HealthyEating.Data;
using HealthyEating.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HealthyEating.Tests;

public class SavedPlanRepositoryTests
{
    private HealthyEatingDbContext context = null!;
    private IRepository<SavedPlan> repository = null!;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<HealthyEatingDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        context = new HealthyEatingDbContext(options);
        repository = new EfRepository<SavedPlan>(context);
    }

    private static SavedPlan NewPlan() => new() { PlanCode = "TEST-001", CatalogItemId = 1, VisitorName = "Богомил Иринчев", Email = "bogomil@example.com", PlannedDate = new DateTime(2026, 7, 10), Status = "Планирано", Notes = "Тест", CreatedOn = DateTime.Now };

    [Test] public async Task Create_AddsPlan() { var item = await repository.AddAsync(NewPlan()); Assert.That(item.Id, Is.GreaterThan(0)); Assert.That(await context.SavedPlans.CountAsync(), Is.EqualTo(1)); }
    [Test] public async Task ReadById_ReturnsPlan() { var item = await repository.AddAsync(NewPlan()); var found = await repository.GetByIdAsync(item.Id); Assert.That(found?.PlanCode, Is.EqualTo("TEST-001")); }
    [Test] public async Task ReadAll_ReturnsAllPlans() { await repository.AddAsync(NewPlan()); var second = NewPlan(); second.PlanCode = "TEST-002"; await repository.AddAsync(second); Assert.That((await repository.GetAllAsync()).Count, Is.EqualTo(2)); }
    [Test] public async Task Update_ChangesStatus() { var item = await repository.AddAsync(NewPlan()); item.Status = "Готово"; await repository.UpdateAsync(item); Assert.That((await repository.GetByIdAsync(item.Id))?.Status, Is.EqualTo("Готово")); }
    [Test] public async Task Delete_RemovesPlan() { var item = await repository.AddAsync(NewPlan()); await repository.DeleteAsync(item.Id); Assert.That(await repository.GetByIdAsync(item.Id), Is.Null); }

    [TearDown] public void Cleanup() => context.Dispose();
}
