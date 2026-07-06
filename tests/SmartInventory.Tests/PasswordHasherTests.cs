using SmartInventory.Infrastructure.Security;

namespace SmartInventory.Tests;

public sealed class PasswordHasherTests
{
    [Fact]
    public void Verify_ReturnsTrue_ForCorrectPassword()
    {
        var hasher = new PasswordHasher();
        var hash = hasher.Hash("Password123!");

        Assert.True(hasher.Verify("Password123!", hash));
        Assert.False(hasher.Verify("wrong-password", hash));
    }
}
