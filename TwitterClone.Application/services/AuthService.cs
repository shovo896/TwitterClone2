using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Application.Repositories;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Services;

public sealed class AuthService(IUserRepository users, IJwtTokenGenerator tokens, IPasswordHasher passwords)
    : IAuthService
{
    public AuthResponseDto? Register(RegisterDto request)
    {
        var user = new User
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = request.Email.Trim()
        };
        user.PasswordHash = passwords.Hash(user, request.Password);
        return users.AddUser(user) is { } saved ? Issue(saved) : null;
    }

    public AuthResponseDto? Login(LoginDto request)
    {
        var user = users.GetUserByEmail(request.Email.Trim());
        return user is not null && passwords.Verify(user, request.Password) ? Issue(user) : null;
    }

    public UserDto? GetUser(Guid id) => users.GetUserById(id) is { } user ? ToDto(user) : null;

    private AuthResponseDto Issue(User user)
    {
        var (value, expiry) = tokens.CreateToken(user.Id, user.Email);
        return new AuthResponseDto(value, expiry, ToDto(user));
    }

    private static UserDto ToDto(User user) =>
        new() { Id = user.Id, FirstName = user.FirstName, LastName = user.LastName, Email = user.Email };
}
