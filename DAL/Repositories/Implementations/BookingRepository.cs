using BookingApp.DAL.Context;
using BookingApp.DAL.Entities;
using BookingApp.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BookingApp.DAL.Repositories.Implementations;

public class BookingRepository(ApplicationDbContext db) : IBookingRepository
{
    public Task<List<Booking>> GetByUserAsync(string userId) =>
        db.Bookings.AsNoTracking().Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt).ToListAsync();

    public Task<Booking?> GetByIdAsync(int id) =>
        db.Bookings.FirstOrDefaultAsync(b => b.Id == id);

    public async Task<bool> TryAddAsync(Booking booking)
    {
        db.Bookings.Add(booking);
        try { await db.SaveChangesAsync(); return true; }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
        { SqlState: PostgresErrorCodes.UniqueViolation })
        { return false; }
    }

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}