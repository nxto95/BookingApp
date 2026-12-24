namespace BookingApp.BLL.Dtos
{
    public record TimeSlotResponse(int Id, int ResourceId, DateTime StartsAt, DateTime EndsAt);

}