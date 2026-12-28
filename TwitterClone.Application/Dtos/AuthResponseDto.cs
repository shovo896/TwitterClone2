namespace TwitterClone.Application.Dtos;

public class AuthResponseDto
{
    public required AccessToken { get; set; }

    public DateOnly? ExpiryAt { get; set; }
    
    
    public  required UserDto UserDto { get; set; } 
    

}