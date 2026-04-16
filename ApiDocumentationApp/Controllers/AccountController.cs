using ApiDocumentationApp.Constants;
using ApiDocumentationApp.Data;
using ApiDocumentationApp.Models;
using ApiDocumentationApp.Options;
using ApiDocumentationApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ApiDocumentationApp.Controllers;

public class AccountController : Controller
{
    private readonly AuthService _authService;
    private readonly ITokenService _tokenService;
    private readonly ApiDocumentationDbContext _db;
    private readonly JwtSettings _jwtSettings;
    private readonly ILogger<AccountController> _logger;

    public AccountController(AuthService authService, ITokenService tokenService, ApiDocumentationDbContext db, IOptions<JwtSettings> jwtSettings, ILogger<AccountController> logger)
    {
        _authService = authService;
        _tokenService = tokenService;
        _db = db;
        _jwtSettings = jwtSettings.Value;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return Redirect(returnUrl ?? "/");
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [Authorize]
    [HttpGet]
    public IActionResult ChangePassword()
    {
        return View(new ChangePasswordViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null, CancellationToken cancellationToken = default)
    {
        returnUrl ??= Url.Content("~/");
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
            return View(model);

        var user = await _authService.ValidateUserAsync(model.UserName, model.Password, cancellationToken);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Invalid user name or password.");
            return View(model);
        }

        var rememberMe = model.RememberMe;
        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken();
        await _tokenService.SaveRefreshTokenAsync(user.Id, refreshToken, rememberMe, cancellationToken);
        await _db.Users
            .Where(u => u.Id == user.Id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(u => u.LastLoginUtc, DateTime.UtcNow)
                .SetProperty(u => u.UpdatedOn, DateTime.UtcNow), cancellationToken);

        var accessExpiry = TimeSpan.FromMinutes(_jwtSettings.AccessTokenExpirationMinutes);
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = HttpContext.Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Path = "/"
        };

        if (rememberMe)
        {
            cookieOptions.MaxAge = accessExpiry;
            Response.Cookies.Append(AuthConstants.AccessTokenCookieName, accessToken, cookieOptions);
            cookieOptions.MaxAge = TimeSpan.FromDays(_jwtSettings.RefreshTokenExpirationDays);
            Response.Cookies.Append(AuthConstants.RefreshTokenCookieName, refreshToken, cookieOptions);
        }
        else
        {
            // Session cookies: no MaxAge/Expires so they are cleared when browser closes
            Response.Cookies.Append(AuthConstants.AccessTokenCookieName, accessToken, cookieOptions);
            Response.Cookies.Append(AuthConstants.RefreshTokenCookieName, refreshToken, cookieOptions);
        }

        HttpContext.Session.SetString("UserId", user.Id.ToString());
        HttpContext.Session.SetString("UserName", user.UserName);

        _logger.LogInformation("User {UserName} logged in", user.UserName);
        return LocalRedirect(returnUrl);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model, CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
            return View(model);

        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdClaim, out var userId))
            return Challenge();

        var changed = await _authService.ChangePasswordAsync(userId, model.CurrentPassword, model.NewPassword, cancellationToken);
        if (!changed)
        {
            ModelState.AddModelError(nameof(ChangePasswordViewModel.CurrentPassword), "Current password is incorrect.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Password updated successfully.";
        _logger.LogInformation("User with ID {UserId} changed password", userId);
        return RedirectToAction(nameof(ChangePassword));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout(string? returnUrl = null, CancellationToken cancellationToken = default)
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (int.TryParse(userIdClaim, out var userId))
            await _tokenService.RevokeAllUserRefreshTokensAsync(userId, cancellationToken);

        Response.Cookies.Delete(AuthConstants.AccessTokenCookieName, new CookieOptions { Path = "/" });
        Response.Cookies.Delete(AuthConstants.RefreshTokenCookieName, new CookieOptions { Path = "/" });
        HttpContext.Session.Clear();

        _logger.LogInformation("User logged out");
        return Redirect(returnUrl ?? "/Account/Login");
    }
}
