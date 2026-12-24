using BookingApp.BLL.Dtos;
using BookingApp.DAL.Repositories.Interfaces;
using BookingApp.DAL.Entities;
using BookingApp.DAL.Enums;
namespace BookingApp.BLL.Services.Implementations;



public class BookingService(IBookingRepository bookings, ITimeSlotRepository slots) : IBookingService
{
    public async Task<ServiceResult<BookingResponse>> CreateAsync(int timeSlotId, string userId)
    {
        var slot = await slots.GetByIdAsync(timeSlotId);
        if (slot is null) return new(ServiceStatus.NotFound);
        if (!slot.Resource.IsActive || slot.StartsAt <= DateTime.UtcNow)
            return new(ServiceStatus.Invalid);

        var booking = new Booking { TimeSlotId = timeSlotId, UserId = userId };
        if (!await bookings.TryAddAsync(booking)) return new(ServiceStatus.Conflict);

        return new(ServiceStatus.Success, Map(booking));
    }

    public async Task<List<BookingResponse>> GetMineAsync(string userId) =>
        (await bookings.GetByUserAsync(userId)).Select(Map).ToList();

    public async Task<ServiceStatus> CancelAsync(int id, string userId, bool isAdmin)
    {
        var booking = await bookings.GetByIdAsync(id);
        if (booking is null || (!isAdmin && booking.UserId != userId))
            return ServiceStatus.NotFound;
        if (booking.Status == BookingStatus.Cancelled) return ServiceStatus.Conflict;

        booking.Status = BookingStatus.Cancelled;
        booking.CancelledAt = DateTime.UtcNow;
        await bookings.SaveChangesAsync();
        return ServiceStatus.Success;
    }

    private static BookingResponse Map(Booking b) =>
        new(b.Id, b.TimeSlotId, b.Status, b.CreatedAt);
}
