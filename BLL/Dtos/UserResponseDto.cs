
namespace BookingApp.BLL.Dtos
{
    public class UserResponseDto
    {
        public string? Id { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public DateTimeOffset? CreatedAt { get; set; }
    }
}