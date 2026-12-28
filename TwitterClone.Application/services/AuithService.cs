using TwitterClone.Application.Interfaces;

namespace TwitterClone.Application.services;

public class AuithService : IAuthService
{

    public AuthService(IUserRepository userRepository,
        ITokenService tokenService, 
        IPasswordHasher passwordHasher)
    {
        _userRepository =userRepository; 
        
        
    }
    public AuthResponse Login(LoginDto loginDto)
    {
        var user = _userRepository.GetUserEmail(logoinDto Email);
        var userAuthorized = _passwordHasher.VerifyPassword(loginDto.Password, user.PasswordHash);
        if (userAuthorized)
        {
            var(token,expiryTime) = _tokenService.GetService(User.Todto(user));

            return new AuthResponseDto
            {
                AccessToken = token,
                ExpiryAt = expiryTime,
                UserDto = user.ToDto()
            }; 
        }
        return null; 
    }
    
}