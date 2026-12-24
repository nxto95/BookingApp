
using BookingApp.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingApp.DAL.Configurations
{
    public class TimeSlotConfigurations : IEntityTypeConfiguration<TimeSlot>
    {
        public void Configure(EntityTypeBuilder<TimeSlot> builder)
        {
            builder.ToTable(t => t.HasCheckConstraint(
           "CK_TimeSlot_Times", "\"EndsAt\" > \"StartsAt\""));

            builder.HasOne(t => t.Resource)
                .WithMany(r => r.TimeSlots)
                .HasForeignKey(t => t.ResourceId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}