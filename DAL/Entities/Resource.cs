// | Resource | Id, Name, Description, IsActive |

namespace BookingApp.DAL.Entities
{
    public class Resource
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<TimeSlot> TimeSlots { get; set; } = [];

    }
}