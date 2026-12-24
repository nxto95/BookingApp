using BookingApp.DAL.Entities;

namespace BookingApp.DAL.Repositories.Interfaces;

public interface ITimeSlotRepository
{
    Task DeleteAsync(TimeSlot slot);
    Task<List<TimeSlot>> GetAvailableAsync(int resourceId, DateTime now);
    Task<TimeSlot?> GetByIdAsync(int id);
    Task<bool> HasBookingsAsync(int id);
    Task<bool> TryAddAsync(TimeSlot slot);
}
