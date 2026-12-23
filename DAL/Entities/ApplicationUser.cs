
using Microsoft.AspNetCore.Identity;

namespace BookingApp.DAL.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public bool IsDeleted { get; set; } = false;
        public DateTimeOffset DeletedAt { get; set; } = default;

    }
}