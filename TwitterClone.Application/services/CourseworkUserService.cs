using TwitterClone.Coursework.Application.Dtos;
using TwitterClone.Coursework.Application.Interfaces;
using TwitterClone.Coursework.Application.Mappings;
using TwitterClone.Coursework.Domain.Entities;

namespace TwitterClone.Coursework.Application.Services;

public sealed class UserService(IUserRepository users, ITweetRepository tweets) : IUserService
{
    public IReadOnlyCollection<UserDto> GetAll() => users.GetAll().OrderBy(user => user.Username).Select(user => user.ToDto()).ToArray();
    public UserDto? GetById(Guid id) => users.GetById(id)?.ToDto();

    public UserDto? Create(CreateUserRequest request)
    {
        if (users.GetByEmail(request.Email) is not null) return null;
        return users.Add(new User(request.Username, request.Email))?.ToDto();
    }

    public UserDto? Update(Guid id, UpdateUserRequest request)
    {
        var user = users.GetById(id);
        if (user is null) return null;
        var duplicate = users.GetByEmail(request.Email);
        if (duplicate is not null && duplicate.Id != id) return null;
        user.UpdateProfile(request.Username, request.Email);
        return users.Update(user)?.ToDto();
    }

    public bool Delete(Guid id)
    {
        if (users.GetById(id) is null) return false;
        foreach (var tweet in tweets.GetAll(id)) tweets.Delete(tweet.Id);
        return users.Delete(id);
    }
}
