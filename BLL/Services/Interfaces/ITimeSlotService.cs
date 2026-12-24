using BookingApp.BLL.Dtos;

namespace BookingApp.BLL.Services.Implementations;

public interface ITimeSlotService
{
    Task<ServiceResult<TimeSlotResponse>> CreateAsync(TimeSlotRequest dto);
    Task<ServiceStatus> DeleteAsync(int id);
    Task<List<TimeSlotResponse>> GetAvailableAsync(int resourceId);
}
