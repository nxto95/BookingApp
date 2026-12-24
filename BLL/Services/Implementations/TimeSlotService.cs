using BookingApp.BLL.Dtos;
using BookingApp.DAL.Repositories.Interfaces;
using BookingApp.DAL.Entities;
namespace BookingApp.BLL.Services.Implementations;

public class TimeSlotService(ITimeSlotRepository slots, IResourceRepository resources) : ITimeSlotService
{
    public async Task<List<TimeSlotResponse>> GetAvailableAsync(int resourceId) =>
        (await slots.GetAvailableAsync(resourceId, DateTime.UtcNow)).Select(Map).ToList();

    public async Task<ServiceResult<TimeSlotResponse>> CreateAsync(TimeSlotRequest dto)
    {
        var start = dto.StartsAt.UtcDateTime;
        var end = dto.EndsAt.UtcDateTime;
        if (end <= start || start <= DateTime.UtcNow) return new(ServiceStatus.Invalid);

        var resource = await resources.GetByIdAsync(dto.ResourceId);
        if (resource is not { IsActive: true }) return new(ServiceStatus.NotFound);

        var slot = new TimeSlot { ResourceId = dto.ResourceId, StartsAt = start, EndsAt = end };
        if (!await slots.TryAddAsync(slot)) return new(ServiceStatus.Conflict);

        return new(ServiceStatus.Success, Map(slot));
    }

    public async Task<ServiceStatus> DeleteAsync(int id)
    {
        var slot = await slots.GetByIdAsync(id);
        if (slot is null) return ServiceStatus.NotFound;
        if (await slots.HasBookingsAsync(id)) return ServiceStatus.Conflict;

        await slots.DeleteAsync(slot);
        return ServiceStatus.Success;
    }

    private static TimeSlotResponse Map(TimeSlot t) =>
        new(t.Id, t.ResourceId, t.StartsAt, t.EndsAt);
}
