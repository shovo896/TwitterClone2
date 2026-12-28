namespace TwitterClone.Application.Dtos;

public class AuthResponseDto
{
    public required AccessToken { get; set; }

    public DateOnly? ExpiryAt { get; set; }
    
    
    public UserDto UserDto { get; set; } 
    

}