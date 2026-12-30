using System.ComponentModel.DataAnnotations;

namespace TwitterClone.Application.Dtos;

public sealed record RegisterDto(
    [Required, StringLength(50)] string FirstName,
    [Required, StringLength(50)] string LastName,
    [Required, EmailAddress, StringLength(254)] string Email,
    [Required, StringLength(128, MinimumLength = 12)] string Password);
