using TwitterClone.Coursework.Domain.Entities;

namespace TwitterClone.Coursework.Application.Interfaces;

public interface IUserRepository
{
    IReadOnlyCollection<User> GetAll();
    User? GetById(Guid id);
    User? GetByEmail(string email);
    User? Add(User user);
    User? Update(User user);
    bool Delete(Guid id);
}
