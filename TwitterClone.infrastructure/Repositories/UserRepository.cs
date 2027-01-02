using TwitterClone.Coursework.Application.Interfaces;
using TwitterClone.Coursework.Domain.Entities;

namespace TwitterClone.Infrastructure.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly object _gate = new();
    private readonly Dictionary<Guid, User> _users = new();

    public IReadOnlyCollection<User> GetAll()
    {
        lock (_gate)
            return _users.Values.ToArray();
    }

    public User? GetById(Guid id)
    {
        lock (_gate)
            return _users.GetValueOrDefault(id);
    }

    public User? GetByEmail(string email)
    {
        lock (_gate)
            return _users.Values.SingleOrDefault(user =>
                string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase));
    }

    public User? Add(User user)
    {
        lock (_gate)
        {
            if (_users.Values.Any(existing =>
                    string.Equals(existing.Email, user.Email, StringComparison.OrdinalIgnoreCase)))
                return null;

            _users.Add(user.Id, user);
            return user;
        }
    }

    public User? Update(User user)
    {
        lock (_gate)
        {
            if (!_users.ContainsKey(user.Id) ||
                _users.Values.Any(other => other.Id != user.Id &&
                    string.Equals(other.Email, user.Email, StringComparison.OrdinalIgnoreCase)))
                return null;

            _users[user.Id] = user;
            return user;
        }
    }

    public bool Delete(Guid id)
    {
        lock (_gate)
            return _users.Remove(id);
    }
}
