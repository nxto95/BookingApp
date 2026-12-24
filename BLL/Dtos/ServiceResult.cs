
namespace BookingApp.BLL.Dtos
{
    public enum ServiceStatus { Success, NotFound, Invalid, Conflict }
    public record ServiceResult<T>(ServiceStatus Status, T? Value = default);
}
