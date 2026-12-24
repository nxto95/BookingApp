using BookingApp.BLL.Dtos;

namespace BookingApp.BLL.Services.Implementations;

public interface IResourceService
{
    Task<ResourceResponse> CreateAsync(ResourceRequest dto);
    Task<bool> DeactivateAsync(int id);
    Task<List<ResourceResponse>> GetAllAsync();
    Task<bool> UpdateAsync(int id, ResourceRequest dto);
}
