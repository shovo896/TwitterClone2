using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Interfaces;

public interface IPasswordHasher
{
    string Hash(User user, string password);
    bool Verify(User user, string password);
}
