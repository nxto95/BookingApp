using System.ComponentModel.DataAnnotations;

public record TimeSlotRequest(
    [Range(1, int.MaxValue)] int ResourceId,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt);