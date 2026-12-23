using LegacyUser = TwitterClone.Domain.Entities.User;
using LegacyUsers = TwitterClone.Application.Repositories.IUserRepository;
using CourseworkUser = TwitterClone.Coursework.Domain.Entities.User;
using CourseworkUsers = TwitterClone.Coursework.Application.Interfaces.IUserRepository;

namespace TwitterClone.Api.Data;

public sealed class CourseworkUserRepository(LegacyUsers users) : CourseworkUsers
{
    public IReadOnlyCollection<CourseworkUser> GetAll() => users.GetUsers().Select(Project).ToArray();
    public CourseworkUser? GetById(Guid id) => users.GetUserById(id) is { } user ? Project(user) : null;
    public CourseworkUser? GetByEmail(string email) => users.GetUserByEmail(email) is { } user ? Project(user) : null;
    public bool Delete(Guid id) => users.DeleteUser(id);

    public CourseworkUser? Add(CourseworkUser user)
    {
        var names = user.Username.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        var legacy = new LegacyUser(user.Id)
        {
            FirstName = names[0],
            LastName = names.Length > 1 ? names[1] : string.Empty,
            Username = user.Username,
            Email = user.Email
        };
        return users.AddUser(legacy) is { } added ? Project(added) : null;
    }

    public CourseworkUser? Update(CourseworkUser user) =>
        users.UpdateCourseworkProfile(user.Id, user.Username, user.Email) is { } updated ? Project(updated) : null;

    private static CourseworkUser Project(LegacyUser user) =>
        new(user.Id, user.CreatedAt, user.Username ?? $"{user.FirstName} {user.LastName}".Trim(), user.Email);
}
