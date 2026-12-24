using BookingApp.BLL.Dtos;
using BookingApp.DAL.Repositories.Interfaces;
using BookingApp.DAL.Entities;
namespace BookingApp.BLL.Services.Implementations;

public class ResourceService(IResourceRepository resources) : IResourceService
{
    public async Task<List<ResourceResponse>> GetAllAsync() =>
        [.. (await resources.GetActiveAsync()).Select(Map)];

    public async Task<ResourceResponse> CreateAsync(ResourceRequest dto)
    {
        var resource = new Resource { Name = dto.Name, Description = dto.Description };
        await resources.AddAsync(resource);
        return Map(resource);
    }

    public async Task<bool> UpdateAsync(int id, ResourceRequest dto)
    {
        var resource = await resources.GetByIdAsync(id);
        if (resource is null) return false;

        resource.Name = dto.Name;
        resource.Description = dto.Description;
        await resources.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeactivateAsync(int id)
    {
        var resource = await resources.GetByIdAsync(id);
        if (resource is null) return false;

        resource.IsActive = false;
        await resources.SaveChangesAsync();
        return true;
    }

    private static ResourceResponse Map(Resource r) => new(r.Id, r.Name, r.Description);
}
