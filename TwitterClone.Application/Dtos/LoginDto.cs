using System.ComponentModel.DataAnnotations;

namespace TwitterClone.Application.Dtos;

public sealed record LoginDto(
    [Required, EmailAddress, StringLength(254)] string Email,
    [Required, StringLength(128)] string Password);
