using HealthyEating.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthyEating.Data;

public class HealthyEatingDbContext(DbContextOptions<HealthyEatingDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<TopicGroup> TopicGroups => Set<TopicGroup>();
    public DbSet<CatalogItem> CatalogItems => Set<CatalogItem>();
    public DbSet<SavedPlan> SavedPlans => Set<SavedPlan>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<TopicGroup>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<CatalogItem>().Property(x => x.NumericValue).HasPrecision(10, 2);
        modelBuilder.Entity<CatalogItem>().HasIndex(x => x.Title).IsUnique();
        modelBuilder.Entity<SavedPlan>().HasIndex(x => x.PlanCode).IsUnique();
        modelBuilder.Entity<CatalogItem>().HasOne(x => x.Category).WithMany(x => x.CatalogItems).HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<CatalogItem>().HasOne(x => x.TopicGroup).WithMany(x => x.CatalogItems).HasForeignKey(x => x.TopicGroupId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<SavedPlan>().HasOne(x => x.CatalogItem).WithMany(x => x.SavedPlans).HasForeignKey(x => x.CatalogItemId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Review>().HasOne(x => x.CatalogItem).WithMany(x => x.Reviews).HasForeignKey(x => x.CatalogItemId).OnDelete(DeleteBehavior.Restrict);
        HealthyEatingSeed.Configure(modelBuilder);
    }
}
