using System.ComponentModel.DataAnnotations;

public record ResourceRequest(
    [Required, StringLength(100)] string Name,
    [StringLength(500)] string? Description);