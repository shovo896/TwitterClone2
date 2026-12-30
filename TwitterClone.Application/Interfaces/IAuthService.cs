using TwitterClone.Application.Dtos;

namespace TwitterClone.Application.Interfaces;

public interface IAuthService
{
    AuthResponseDto? Register(RegisterDto request);
    AuthResponseDto? Login(LoginDto request);
    UserDto? GetUser(Guid id);
}
