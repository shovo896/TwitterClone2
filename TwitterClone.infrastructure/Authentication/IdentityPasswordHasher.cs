using Microsoft.AspNetCore.Identity;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Infrastructure.Authentication;

public sealed class IdentityPasswordHasher(IPasswordHasher<User> identity)
    : TwitterClone.Application.Interfaces.IPasswordHasher
{
    public string Hash(User user, string password) => identity.HashPassword(user, password);

    public bool Verify(User user, string password) =>
        !string.IsNullOrEmpty(user.PasswordHash) &&
        identity.VerifyHashedPassword(user, user.PasswordHash, password) != PasswordVerificationResult.Failed;
}
