using Microsoft.EntityFrameworkCore;

namespace HealthyEating.Data.Repositories;

public class EfRepository<T>(HealthyEatingDbContext db) : IRepository<T> where T : class
{
    public async Task<IReadOnlyList<T>> GetAllAsync() => await db.Set<T>().ToListAsync();
    public async Task<T?> GetByIdAsync(int id) => await db.Set<T>().FindAsync(id);
    public async Task<T> AddAsync(T entity)
    {
        db.Set<T>().Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }
    public async Task UpdateAsync(T entity)
    {
        db.Set<T>().Update(entity);
        await db.SaveChangesAsync();
    }
    public async Task DeleteAsync(int id)
    {
        var entity = await GetByIdAsync(id);
        if (entity is null) return;
        db.Set<T>().Remove(entity);
        await db.SaveChangesAsync();
    }
}
