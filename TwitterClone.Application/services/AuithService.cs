using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Application.Repositories;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Services;

public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenGenerator _tokenService;
    private readonly IPasswordHasher _passwordHasher;

    public AuthService(
        IUserRepository userRepository,
        IJwtTokenGenerator tokenService,
        IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _passwordHasher = passwordHasher;
    }

    public AuthResponseDto? Login(LoginDto loginDto)
    {
        ArgumentNullException.ThrowIfNull(loginDto);
        if (string.IsNullOrWhiteSpace(loginDto.Email) || string.IsNullOrWhiteSpace(loginDto.Password))
            return null;

        var user = _userRepository.GetUserByEmail(loginDto.Email.Trim());
        if (user is null ||
            !_passwordHasher.VerifyPassword(user, loginDto.Password, user.PasswordHash))
            return null;

        return new AuthResponseDto
        {
            AccessToken = _tokenService.CreateToken(user.Id, user.Email),
            UserDto = new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email
            }
        };
    }

    public AuthResponseDto? Logout() => null;
}