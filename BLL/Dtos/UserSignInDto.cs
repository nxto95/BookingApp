using System.ComponentModel.DataAnnotations;

public record UserSignInDto(
    [Required, EmailAddress] string Email,
    [Required] string Password);