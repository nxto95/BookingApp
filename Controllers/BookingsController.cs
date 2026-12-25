using BookingApp.BLL.Dtos;
using BookingApp.BLL.Services.Implementations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingApp.Controllers;

public record CreateBookingRequest(int TimeSlotId);

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController(IBookingService bookings) : ControllerBase
{
    private string UserId => User.FindFirst("sub")!.Value;

    [HttpPost]
    public async Task<IActionResult> Create(CreateBookingRequest dto)
    {
        var result = await bookings.CreateAsync(dto.TimeSlotId, UserId);
        return result.Status switch
        {
            ServiceStatus.Success => StatusCode(StatusCodes.Status201Created, result.Value),
            ServiceStatus.NotFound => NotFound(),
            ServiceStatus.Conflict => Conflict("This slot is already booked."),
            _ => BadRequest("This slot can't be booked.")
        };
    }

    [HttpGet("mine")]
    public async Task<IActionResult> Mine() => Ok(await bookings.GetMineAsync(UserId));

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id) =>
        await bookings.CancelAsync(id, UserId, User.IsInRole("Admin")) switch
        {
            ServiceStatus.Success => NoContent(),
            ServiceStatus.NotFound => NotFound(),
            _ => Conflict("This booking is already cancelled.")
        };
}