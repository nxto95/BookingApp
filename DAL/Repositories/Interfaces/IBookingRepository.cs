using BookingApp.DAL.Entities;

namespace BookingApp.DAL.Repositories.Interfaces;

public interface IBookingRepository
{
    Task<Booking?> GetByIdAsync(int id);
    Task<List<Booking>> GetByUserAsync(string userId);
    Task SaveChangesAsync();
    Task<bool> TryAddAsync(Booking booking);
}
