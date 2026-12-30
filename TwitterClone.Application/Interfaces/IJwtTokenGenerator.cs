namespace TwitterClone.Application.Interfaces;

public interface IJwtTokenGenerator
{
    (string Value, DateTime ExpiresAt) CreateToken(Guid userId, string email);
}
