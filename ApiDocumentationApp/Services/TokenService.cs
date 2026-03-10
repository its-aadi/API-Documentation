using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using ApiDocumentationApp.Data;
using ApiDocumentationApp.Data.Entities;
using ApiDocumentationApp.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ApiDocumentationApp.Services;

public class TokenService : ITokenService
{
    private readonly ApiDocumentationDbContext _db;
    private readonly JwtSettings _jwtSettings;

    public TokenService(ApiDocumentationDbContext db, IOptions<JwtSettings> jwtSettings)
    {
        _db = db;
        _jwtSettings = jwtSettings.Value;
    }

    public string GenerateAccessToken(User user)
    {
        var key = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
            System.Text.Encoding.UTF8.GetBytes(_jwtSettings.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.UserName),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        var token = new JwtSecurityToken(
            _jwtSettings.Issuer,
            _jwtSettings.Audience,
            claims,
            expires: expires,
            signingCredentials: creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        var bytes = new byte[64];
        using (var rng = RandomNumberGenerator.Create())
            rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }

    public async Task<Data.Entities.RefreshToken> SaveRefreshTokenAsync(int userId, string token, bool rememberMe = true, CancellationToken cancellationToken = default)
    {
        var expiresAt = rememberMe
            ? DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays)
            : DateTime.UtcNow.AddHours(_jwtSettings.RefreshTokenExpirationHoursWhenNotRemembered);
        var entity = new Data.Entities.RefreshToken
        {
            UserId = userId,
            Token = token,
            ExpiresAtUtc = expiresAt,
            IsPersistent = rememberMe,
            IsActive = true,
            CreatedOn = DateTime.UtcNow
        };
        _db.RefreshTokens.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<Data.Entities.RefreshToken?> GetRefreshTokenEntityAsync(string token, CancellationToken cancellationToken = default)
    {
        return await _db.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Token == token && rt.IsActive && rt.RevokedAtUtc == null && rt.ExpiresAtUtc > DateTime.UtcNow, cancellationToken);
    }

    public async Task<User?> ValidateRefreshTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        var refreshToken = await _db.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Token == token && rt.IsActive && rt.RevokedAtUtc == null && rt.ExpiresAtUtc > DateTime.UtcNow, cancellationToken);
        return refreshToken?.User;
    }

    public async Task RevokeRefreshTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        var entity = await _db.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == token, cancellationToken);
        if (entity != null)
        {
            entity.IsActive = false;
            entity.RevokedAtUtc = DateTime.UtcNow;
            entity.UpdatedOn = DateTime.UtcNow;
            await _db.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task RevokeAllUserRefreshTokensAsync(int userId, CancellationToken cancellationToken = default)
    {
        var tokens = await _db.RefreshTokens.Where(rt => rt.UserId == userId && rt.IsActive).ToListAsync(cancellationToken);
        foreach (var t in tokens)
        {
            t.IsActive = false;
            t.RevokedAtUtc = DateTime.UtcNow;
            t.UpdatedOn = DateTime.UtcNow;
        }
        await _db.SaveChangesAsync(cancellationToken);
    }
}
