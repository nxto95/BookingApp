using BookingApp.BLL.Dtos;
using BookingApp.BLL.Services;
using BookingApp.BLL.Services.Implementations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingApp.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class TimeSlotsController(ITimeSlotService slots) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(TimeSlotRequest dto)
    {
        var result = await slots.CreateAsync(dto);
        return result.Status switch
        {
            ServiceStatus.Success => StatusCode(StatusCodes.Status201Created, result.Value),
            ServiceStatus.NotFound => NotFound(),
            ServiceStatus.Conflict => Conflict("This slot overlaps another one."),
            _ => BadRequest("Times must be in the future and end after start.")
        };
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        await slots.DeleteAsync(id) switch
        {
            ServiceStatus.Success => NoContent(),
            ServiceStatus.NotFound => NotFound(),
            _ => Conflict("This slot has booking history.")
        };
}