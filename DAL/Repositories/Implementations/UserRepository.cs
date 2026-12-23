

using BookingApp.DAL.Context;
using BookingApp.DAL.Repositories.Interfaces;

namespace BookingApp.DAL.Repositories.Implementations
{
    public class UserRepository(ApplicationDbContext _context) : IUserRepository
    {
        public async Task<bool> UserExistsByEmailAsync(string email)
        {
            return _context.Users.Any(user => user.Email == email);
        }

        public async Task<bool> UserExistsByUsernameAsync(string username)
        {
            return _context.Users.Any(user => user.UserName == username);
        }
    }
}