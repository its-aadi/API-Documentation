using ApiDocumentationApp.Data.Entities;

namespace ApiDocumentationApp.Services;

public interface ITokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    Task<Data.Entities.RefreshToken> SaveRefreshTokenAsync(int userId, string token, bool rememberMe = true, CancellationToken cancellationToken = default);
    Task<Data.Entities.RefreshToken?> GetRefreshTokenEntityAsync(string token, CancellationToken cancellationToken = default);
    Task<User?> ValidateRefreshTokenAsync(string token, CancellationToken cancellationToken = default);
    Task RevokeRefreshTokenAsync(string token, CancellationToken cancellationToken = default);
    Task RevokeAllUserRefreshTokensAsync(int userId, CancellationToken cancellationToken = default);
}
