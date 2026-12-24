using BookingApp.DAL.Context;
using BookingApp.DAL.Entities;
using BookingApp.DAL.Enums;
using BookingApp.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BookingApp.DAL.Repositories.Implementations;

public class TimeSlotRepository(ApplicationDbContext db) : ITimeSlotRepository
{
    public Task<List<TimeSlot>> GetAvailableAsync(int resourceId, DateTime now) =>
        db.TimeSlots.AsNoTracking()
            .Where(t => t.ResourceId == resourceId && t.Resource.IsActive && t.StartsAt > now
                && !t.Bookings.Any(b => b.Status == BookingStatus.Active))
            .OrderBy(t => t.StartsAt)
            .ToListAsync();

    public Task<TimeSlot?> GetByIdAsync(int id) =>
        db.TimeSlots.Include(t => t.Resource).FirstOrDefaultAsync(t => t.Id == id);

    public Task<bool> HasBookingsAsync(int id) =>
        db.Bookings.AnyAsync(b => b.TimeSlotId == id);

    public async Task<bool> TryAddAsync(TimeSlot slot)
    {
        db.TimeSlots.Add(slot);
        try { await db.SaveChangesAsync(); return true; }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
        { SqlState: PostgresErrorCodes.ExclusionViolation })
        { return false; }
    }

    public async Task DeleteAsync(TimeSlot slot)
    {
        db.TimeSlots.Remove(slot);
        await db.SaveChangesAsync();
    }
}
