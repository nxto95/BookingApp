using BookingApp.BLL.Dtos;
using Microsoft.AspNetCore.Identity;

namespace BookingApp.BLL.Services;

public interface IAuthService
{
    Task<IdentityResult> RegisterAsync(UserRegisterDto dto);
    Task<string?> LoginAsync(UserSignInDto dto);
}