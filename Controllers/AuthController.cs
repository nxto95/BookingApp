
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using BookingApp.BLL.Dtos;
using BookingApp.DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace BookingApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn, IConfiguration configurations) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRegisterDto dto)
        {
            var user = new ApplicationUser
            {
                UserName = dto.Username,
                Email = dto.Email,
            };
            var result = await users.CreateAsync(user, dto.Password);
            if (!result.Succeeded) return BadRequest(result.Errors);

            await users.AddToRoleAsync(user, "User");
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserSignInDto dto)
        {
            var user = await users.FindByEmailAsync(dto.Email);
            if (user is null) return Unauthorized();

            var claims = new List<Claim>
            {
                new("sub",user.Id)
            };

            var userRoles = await users.GetRolesAsync(user);
            foreach (var role in userRoles)
            {
                claims.Add(new Claim("role", role));
            }

            var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Issuer = "BookingApi",
                Audience = "BookingApi",
                Expires = DateTime.UtcNow.AddMinutes(30),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configurations["Jwt:Key"]!)), SecurityAlgorithms.HmacSha256)
            });
            return Ok(new { token });
        }


        [Authorize]
        [HttpGet("me")]
        public IActionResult Me() => Ok(new { userId = User.FindFirst("sub")!.Value });
    }
}