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
}
