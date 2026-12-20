using Xunit;
using FixFlow.Services;

namespace FixFlow.Tests;

public class PasswordServiceTests
{
    [Fact]
    public void HashPassword_CanBeVerified()
    {
        var service = new PasswordService();
        var hash = service.HashPassword("FixFlow-Test-Pass-2026!");

        Assert.True(service.VerifyPassword("FixFlow-Test-Pass-2026!", hash));
    }

    [Fact]
    public void VerifyPassword_RejectsIncorrectPassword()
    {
        var service = new PasswordService();
        var hash = service.HashPassword("FixFlow-Test-Pass-2026!");

        Assert.False(service.VerifyPassword("Wrong-Password-2026!", hash));
    }

    [Fact]
    public void HashPassword_UsesUniqueSaltForEachHash()
    {
        var service = new PasswordService();
        const string password = "FixFlow-Test-Pass-2026!";

        var firstHash = service.HashPassword(password);
        var secondHash = service.HashPassword(password);

        Assert.NotEqual(firstHash, secondHash);
        Assert.True(service.VerifyPassword(password, firstHash));
        Assert.True(service.VerifyPassword(password, secondHash));
    }
}
