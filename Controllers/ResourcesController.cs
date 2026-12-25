using BookingApp.BLL.Dtos;
using BookingApp.BLL.Services.Implementations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResourcesController(IResourceService resources, ITimeSlotService slots) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await resources.GetAllAsync());

    [HttpGet("{id:int}/slots")]
    public async Task<IActionResult> GetSlots(int id) => Ok(await slots.GetAvailableAsync(id));

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(ResourceRequest dto) =>
        StatusCode(StatusCodes.Status201Created, await resources.CreateAsync(dto));

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ResourceRequest dto) =>
        await resources.UpdateAsync(id, dto) ? NoContent() : NotFound();

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Deactivate(int id) =>
        await resources.DeactivateAsync(id) ? NoContent() : NotFound();
}