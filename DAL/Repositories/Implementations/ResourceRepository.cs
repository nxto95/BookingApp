using BookingApp.DAL.Context;
using BookingApp.DAL.Entities;
using BookingApp.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookingApp.DAL.Repositories.Implementations;

public class ResourceRepository(ApplicationDbContext db) : IResourceRepository
{
    public Task<List<Resource>> GetActiveAsync() =>
        db.Resources.AsNoTracking().Where(r => r.IsActive).OrderBy(r => r.Name).ToListAsync();

    public Task<Resource?> GetByIdAsync(int id) =>
        db.Resources.FirstOrDefaultAsync(r => r.Id == id);

    public async Task AddAsync(Resource resource)
    {
        db.Resources.Add(resource);
        await db.SaveChangesAsync();
    }

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
