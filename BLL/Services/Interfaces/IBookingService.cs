using BookingApp.BLL.Dtos;

namespace BookingApp.BLL.Services.Implementations;

public interface IBookingService
{
    Task<ServiceStatus> CancelAsync(int id, string userId, bool isAdmin);
    Task<ServiceResult<BookingResponse>> CreateAsync(int timeSlotId, string userId);
    Task<List<BookingResponse>> GetMineAsync(string userId);
}
