
using BookingApp.BLL.Dtos;
using BookingApp.BLL.Services;
using Microsoft.AspNetCore.Mvc;


namespace BookingApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(IAuthService _authService) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto dto)
        {
            try
            {
                await _authService.RegisterAsync(dto);
                return StatusCode(StatusCodes.Status201Created);
            }
            catch (Exception ex)
            {
                return BadRequest(new { ex.Message });
            }

        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserSignInDto dto)
        {
            try
            {
                string? result = await _authService.LoginAsync(dto);
                return Ok(new { result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { ex.Message });
            }
        }
    }
}