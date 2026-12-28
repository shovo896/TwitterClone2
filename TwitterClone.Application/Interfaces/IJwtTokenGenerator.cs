namespace TwitterClone.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string CreateToken(Guid userId, string email);
}
