using TwitterClone.Application.Interfaces;

namespace TwitterClone.Application.services;

public class AuithService : IAuthService
{

    public AuthService(IUserRepository userRepository)
    {
        _userRepository =userRepository; 
        
        
    }
    public AuthResponse Login(LoginDto loginDto)
    {
        var user = _userRepository.GetUserEmail(logoinDto Email);
    }
    
}