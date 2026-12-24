// | Booking | Id, TimeSlotId, UserId, Status, CreatedAt, CancelledAt |

using BookingApp.DAL.Enums;

namespace BookingApp.DAL.Entities
{


    public class Booking
    {
        public int Id { get; set; }
        public int TimeSlotId { get; set; }
        public TimeSlot TimeSlot { get; set; } = null!;
        public string UserId { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;
        public BookingStatus Status { get; set; } = BookingStatus.Active;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CancelledAt { get; set; }


    }
}