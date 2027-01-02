using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Interfaces;

public interface IPasswordHasher
{
    bool VerifyPassword(User user, string providedPassword, string passwordHash);
}