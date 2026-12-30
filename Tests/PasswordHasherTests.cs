using Microsoft.AspNetCore.Identity;
using TwitterClone.Domain.Entities;
using TwitterClone.Infrastructure.Authentication;
using Xunit;

namespace TwitterClone.Tests;

public sealed class PasswordHasherTests
{
    [Fact]
    public void OnlyTheRegisteredPasswordVerifies()
    {
        var passwords = new IdentityPasswordHasher(new PasswordHasher<User>());
        var user = new User();
        const string password = "Course-demo-password";

        Assert.False(passwords.Verify(user, password));
        user.PasswordHash = passwords.Hash(user, password);
        Assert.NotEqual(password, user.PasswordHash);
        Assert.True(passwords.Verify(user, password));
        Assert.False(passwords.Verify(user, "Different-password"));
    }
}
