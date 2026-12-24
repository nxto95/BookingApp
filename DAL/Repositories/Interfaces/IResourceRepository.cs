using BookingApp.DAL.Entities;

namespace BookingApp.DAL.Repositories.Interfaces;

public interface IResourceRepository
{
    Task AddAsync(Resource resource);
    Task<List<Resource>> GetActiveAsync();
    Task<Resource?> GetByIdAsync(int id);
    Task SaveChangesAsync();
}
