using ApiDocumentationApp.Data;
using ApiDocumentationApp.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiDocumentationApp.Services;

public class AuthService
{
    private readonly ApiDocumentationDbContext _db;

    public AuthService(ApiDocumentationDbContext db)
    {
        _db = db;
    }

    public async Task<User?> ValidateUserAsync(string userNameOrEmail, string password, CancellationToken cancellationToken = default)
    {
        var user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u =>
                u.IsActive &&
                (u.UserName == userNameOrEmail || (u.EmailId != null && u.EmailId == userNameOrEmail)),
                cancellationToken);
        if (user == null)
            return null;

        if (BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            return user;

        return null;
    }

    public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword, CancellationToken cancellationToken = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId && u.IsActive, cancellationToken);
        if (user == null)
            return false;

        if (!BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
            return false;

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        user.UpdatedOn = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
