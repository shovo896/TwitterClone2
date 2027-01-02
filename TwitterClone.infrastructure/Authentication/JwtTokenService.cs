using Microsoft.Extensions.Options;
using TwitterClone.Coursework.Application.Dtos;
using TwitterClone.Application.Interfaces;

namespace TwitterClone.Infrastructure.Authentication;

public sealed class JwtTokenService(
    IJwtTokenGenerator tokenGenerator,
    IOptions<JwtOptions> options) : ITokenService
{
    public (string, DateOnly) GetToken(UserDto user)
    {
        ArgumentNullException.ThrowIfNull(user);
        var expiresAt = DateTime.UtcNow.AddMinutes(options.Value.ExpirationMinutes);
        return (tokenGenerator.CreateToken(user.Id, user.Email), DateOnly.FromDateTime(expiresAt));
    }
}