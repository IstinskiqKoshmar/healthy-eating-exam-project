using HealthyEating.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthyEating.Data;

public static class HealthyEatingSeed
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
    new Category { Id = 1, Name = "Протеини", Description = "Категория за храни: Протеини.", Icon = "★", IsActive = true },
    new Category { Id = 2, Name = "Въглехидрати", Description = "Категория за храни: Въглехидрати.", Icon = "★", IsActive = true },
    new Category { Id = 3, Name = "Мазнини", Description = "Категория за храни: Мазнини.", Icon = "★", IsActive = true },
    new Category { Id = 4, Name = "Плодове", Description = "Категория за храни: Плодове.", Icon = "★", IsActive = true },
    new Category { Id = 5, Name = "Зеленчуци", Description = "Категория за храни: Зеленчуци.", Icon = "★", IsActive = true }
        );
        modelBuilder.Entity<TopicGroup>().HasData(
    new TopicGroup { Id = 1, Name = "Отслабване", Description = "Група „Отслабване“ в приложението.", Focus = "Цел", IsActive = true },
    new TopicGroup { Id = 2, Name = "Мускулна маса", Description = "Група „Мускулна маса“ в приложението.", Focus = "Цел", IsActive = true },
    new TopicGroup { Id = 3, Name = "Енергия", Description = "Група „Енергия“ в приложението.", Focus = "Цел", IsActive = true },
    new TopicGroup { Id = 4, Name = "Баланс", Description = "Група „Баланс“ в приложението.", Focus = "Цел", IsActive = true },
    new TopicGroup { Id = 5, Name = "Детокс", Description = "Група „Детокс“ в приложението.", Focus = "Цел", IsActive = true }
        );
        modelBuilder.Entity<CatalogItem>().HasData(
    new CatalogItem { Id = 1, Title = "Овесени ядки", CategoryId = 2, TopicGroupId = 3, ShortDescription = "Закуска с бавни въглехидрати.", Details = "Подходяща за начало на деня и дълготрайна енергия.", MainInfo = "фибри", SecondaryInfo = "Калории: 380 kcal", NumericValue = 380m, Rating = 4.5, IsFeatured = true, IsAccessible = true, Tag = "Въглехидрати" },
    new CatalogItem { Id = 2, Title = "Пилешко филе", CategoryId = 1, TopicGroupId = 2, ShortDescription = "Източник на чист протеин.", Details = "Често се използва във фитнес менюта.", MainInfo = "100 г", SecondaryInfo = "Калории: 165 kcal", NumericValue = 165m, Rating = 4.6, IsFeatured = true, IsAccessible = true, Tag = "Протеини" },
    new CatalogItem { Id = 3, Title = "Авокадо", CategoryId = 3, TopicGroupId = 4, ShortDescription = "Храна с полезни мазнини.", Details = "Подходящо за салати и здравословни сандвичи.", MainInfo = "омега мазнини", SecondaryInfo = "Калории: 160 kcal", NumericValue = 160m, Rating = 4.7, IsFeatured = true, IsAccessible = true, Tag = "Мазнини" },
    new CatalogItem { Id = 4, Title = "Ябълка", CategoryId = 4, TopicGroupId = 1, ShortDescription = "Лек плод с фибри.", Details = "Подходящ за междинно хранене.", MainInfo = "1 брой", SecondaryInfo = "Калории: 95 kcal", NumericValue = 95m, Rating = 4.8, IsFeatured = true, IsAccessible = true, Tag = "Плодове" },
    new CatalogItem { Id = 5, Title = "Броколи", CategoryId = 5, TopicGroupId = 5, ShortDescription = "Зеленчук с витамини и минерали.", Details = "Може да се приготви на пара или фурна.", MainInfo = "витамин C", SecondaryInfo = "Калории: 55 kcal", NumericValue = 55m, Rating = 4.4, IsFeatured = true, IsAccessible = true, Tag = "Зеленчуци" },
    new CatalogItem { Id = 6, Title = "Кисело мляко", CategoryId = 1, TopicGroupId = 4, ShortDescription = "Традиционна храна с пробиотици.", Details = "Подпомага храносмилането и баланса.", MainInfo = "200 г", SecondaryInfo = "Калории: 120 kcal", NumericValue = 120m, Rating = 4.5, IsFeatured = true, IsAccessible = true, Tag = "Протеини" }
        );
        modelBuilder.Entity<SavedPlan>().HasData(
    new SavedPlan { Id = 1, PlanCode = "HEA-0001", CatalogItemId = 1, VisitorName = "Богомил Иринчев", Email = "bogomil@example.com", PlannedDate = new DateTime(2026, 7, 11), Status = "Планирано", Notes = "Запис за портфолио проект.", CreatedOn = new DateTime(2026, 6, 11) },
    new SavedPlan { Id = 2, PlanCode = "HEA-0002", CatalogItemId = 2, VisitorName = "Богомил Иринчев", Email = "bogomil@example.com", PlannedDate = new DateTime(2026, 7, 12), Status = "Планирано", Notes = "Запис за портфолио проект.", CreatedOn = new DateTime(2026, 6, 12) },
    new SavedPlan { Id = 3, PlanCode = "HEA-0003", CatalogItemId = 3, VisitorName = "Богомил Иринчев", Email = "bogomil@example.com", PlannedDate = new DateTime(2026, 7, 13), Status = "Планирано", Notes = "Запис за портфолио проект.", CreatedOn = new DateTime(2026, 6, 13) },
    new SavedPlan { Id = 4, PlanCode = "HEA-0004", CatalogItemId = 4, VisitorName = "Богомил Иринчев", Email = "bogomil@example.com", PlannedDate = new DateTime(2026, 7, 14), Status = "Планирано", Notes = "Запис за портфолио проект.", CreatedOn = new DateTime(2026, 6, 14) },
    new SavedPlan { Id = 5, PlanCode = "HEA-0005", CatalogItemId = 5, VisitorName = "Богомил Иринчев", Email = "bogomil@example.com", PlannedDate = new DateTime(2026, 7, 15), Status = "Планирано", Notes = "Запис за портфолио проект.", CreatedOn = new DateTime(2026, 6, 15) }
        );
        modelBuilder.Entity<Review>().HasData(
    new Review { Id = 1, CatalogItemId = 1, AuthorName = "Богомил Иринчев", Rating = 5, Comment = "Полезен запис в приложението.", CreatedOn = new DateTime(2026, 6, 16) },
    new Review { Id = 2, CatalogItemId = 2, AuthorName = "Богомил Иринчев", Rating = 4, Comment = "Полезен запис в приложението.", CreatedOn = new DateTime(2026, 6, 17) },
    new Review { Id = 3, CatalogItemId = 3, AuthorName = "Богомил Иринчев", Rating = 5, Comment = "Полезен запис в приложението.", CreatedOn = new DateTime(2026, 6, 18) },
    new Review { Id = 4, CatalogItemId = 4, AuthorName = "Богомил Иринчев", Rating = 4, Comment = "Полезен запис в приложението.", CreatedOn = new DateTime(2026, 6, 19) },
    new Review { Id = 5, CatalogItemId = 5, AuthorName = "Богомил Иринчев", Rating = 5, Comment = "Полезен запис в приложението.", CreatedOn = new DateTime(2026, 6, 20) }
        );
    }
}
