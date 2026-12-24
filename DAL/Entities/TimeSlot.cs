// | TimeSlot | Id, ResourceId, StartsAt, EndsAt |

namespace BookingApp.DAL.Entities
{
    public class TimeSlot
    {
        public int Id { get; set; }
        public int ResourceId { get; set; }
        public Resource Resource { get; set; } = null!;
        public DateTime StartsAt { get; set; } // UTC
        public DateTime EndsAt { get; set; }   // UTC
        public ICollection<Booking> Bookings { get; set; } = [];

    }
}