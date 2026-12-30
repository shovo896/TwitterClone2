namespace TwitterClone.Application.Dtos;

public sealed record AuthResponseDto(string AccessToken, DateTime ExpiresAt, UserDto User);
