namespace BookingApp.BLL.Dtos
{
    public record TimeSlotRequest(int ResourceId, DateTimeOffset StartsAt, DateTimeOffset EndsAt);

}