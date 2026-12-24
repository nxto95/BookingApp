using BookingApp.DAL.Enums;

namespace BookingApp.BLL.Dtos
{
    public record BookingResponse(int Id, int TimeSlotId, BookingStatus Status, DateTime CreatedAt);

}


