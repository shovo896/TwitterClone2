using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;

namespace TwitterClone.Infrastructure.Authentication;

public class JwtTokenService : ITokenService
{

    public (string, DateOnly) GetToken()
    {
        return (string.Empty,DateOnly.FromDateTime(DateTime.UtcNow));
        
    }
    
}