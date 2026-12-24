using System.Security.Claims;
using System.Text;
using BookingApp.BLL.Dtos;
using BookingApp.DAL.Entities;
using BookingApp.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace BookingApp.BLL.Services.Implementations;

public class AuthService(
    UserManager<ApplicationUser> users,
    SignInManager<ApplicationUser> signIn,
    IConfiguration config,
    IUserRepository _userRepository
    ) : IAuthService
{
    public async Task<IdentityResult> RegisterAsync(UserRegisterDto dto)
    {
        if (await _userRepository.UserExistsByEmailAsync(dto.Email))
            throw new Exception("Email already exists");
        if (await _userRepository.UserExistsByUsernameAsync(dto.Username))
            throw new Exception("Username already exists");

        var user = new ApplicationUser { UserName = dto.Username, Email = dto.Email };
        var result = await users.CreateAsync(user, dto.Password);
        Console.WriteLine($"result => {result}");

        if (!result.Succeeded) return result;
        Console.WriteLine($"result => {result}");

        return await users.AddToRoleAsync(user, "User");
    }

    public async Task<string?> LoginAsync(UserSignInDto dto)
    {
        var user = await users.FindByEmailAsync(dto.Email);
        if (user is null) return null;

        var check = await signIn.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: true);
        if (!check.Succeeded) return null;

        return await CreateTokenAsync(user);
    }

    private async Task<string> CreateTokenAsync(ApplicationUser user)
    {
        var claims = new List<Claim> { new("sub", user.Id) };
        foreach (var role in await users.GetRolesAsync(user))
            claims.Add(new Claim("role", role));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));

        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = "BookingApp",
            Audience = "BookingApp",
            Expires = DateTime.UtcNow.AddMinutes(30),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        });
    }
}