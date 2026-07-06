using SmartInventory.Domain.Models;

namespace SmartInventory.Application.Interfaces;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
}

public interface ITokenService
{
    string CreateAccessToken(User user);
    RefreshToken CreateRefreshToken(Guid userId);
}
