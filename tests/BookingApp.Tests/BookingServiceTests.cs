using BookingApp.BLL.Services.Implementations;
using BookingApp.BLL.Dtos;
using BookingApp.DAL.Entities;
using BookingApp.DAL.Repositories.Interfaces;
using NSubstitute;

namespace BookingApp.Tests;

public class BookingServiceTests
{
    private readonly IBookingRepository _bookings = Substitute.For<IBookingRepository>();
    private readonly ITimeSlotRepository _slots = Substitute.For<ITimeSlotRepository>();
    private BookingService Service => new(_bookings, _slots);

    private void GivenSlot(int hoursFromNow, bool active = true) =>
        _slots.GetByIdAsync(1).Returns(new TimeSlot
        {
            Id = 1,
            StartsAt = DateTime.UtcNow.AddHours(hoursFromNow),
            Resource = new Resource { Name = "Room A", IsActive = active }
        });

    [Theory]
    [InlineData(-1, true)]   // past slot
    [InlineData(1, false)]   // inactive resource
    public async Task Create_UnbookableSlot_ReturnsInvalid(int hours, bool active)
    {
        GivenSlot(hours, active);

        var result = await Service.CreateAsync(1, "user-1");

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        await _bookings.DidNotReceive().TryAddAsync(Arg.Any<Booking>());
    }

    [Theory]
    [InlineData(true, ServiceStatus.Success)]
    [InlineData(false, ServiceStatus.Conflict)]
    public async Task Create_ValidSlot_ReturnsExpected(bool added, ServiceStatus expected)
    {
        GivenSlot(1);
        _bookings.TryAddAsync(Arg.Any<Booking>()).Returns(added);

        var result = await Service.CreateAsync(1, "user-1");

        Assert.Equal(expected, result.Status);
    }

    [Theory]
    [InlineData("owner", false, ServiceStatus.Success)]
    [InlineData("other", false, ServiceStatus.NotFound)]
    [InlineData("other", true, ServiceStatus.Success)]
    public async Task Cancel_ChecksOwnership(string userId, bool isAdmin, ServiceStatus expected)
    {
        _bookings.GetByIdAsync(1).Returns(new Booking { Id = 1, UserId = "owner" });

        Assert.Equal(expected, await Service.CancelAsync(1, userId, isAdmin));
    }
}