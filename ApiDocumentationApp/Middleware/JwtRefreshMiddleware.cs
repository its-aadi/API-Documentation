using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ApiDocumentationApp.Constants;
using ApiDocumentationApp.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ApiDocumentationApp.Middleware;

/// <summary>
/// Runs after authentication. When the user is not authenticated (e.g. JWT expired or missing),
/// tries to refresh using the refresh token cookie. On success, sets new cookies and context.User for this request.
/// On failure, clears cookies and redirects to login (for browser requests).
/// </summary>
public class JwtRefreshMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<JwtRefreshMiddleware> _logger;

    public JwtRefreshMiddleware(RequestDelegate next, ILogger<JwtRefreshMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, ITokenService tokenService, IOptions<ApiDocumentationApp.Options.JwtSettings> jwtOptions)
    {
        var path = context.Request.Path.Value ?? "";
        if (path.StartsWith("/Account/Login", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/Account/Logout", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/lib", StringComparison.Ordinal) ||
            path.StartsWith("/css", StringComparison.Ordinal) ||
            path.StartsWith("/js", StringComparison.Ordinal))
        {
            await _next(context);
            return;
        }

        // If already authenticated (valid JWT in cookie), continue
        if (context.User.Identity?.IsAuthenticated == true)
        {
            await _next(context);
            return;
        }

        var refreshToken = context.Request.Cookies[AuthConstants.RefreshTokenCookieName];
        if (string.IsNullOrEmpty(refreshToken))
        {
            ClearAuthCookies(context);
            if (IsBrowserRequest(context))
            {
                context.Response.Redirect("/Account/Login?returnUrl=" + Uri.EscapeDataString(path + context.Request.QueryString));
                return;
            }
            context.Response.StatusCode = 401;
            return;
        }

        var refreshTokenEntity = await tokenService.GetRefreshTokenEntityAsync(refreshToken, context.RequestAborted);
        if (refreshTokenEntity?.User == null)
        {
            ClearAuthCookies(context);
            if (IsBrowserRequest(context))
            {
                context.Response.Redirect("/Account/Login?returnUrl=" + Uri.EscapeDataString(path + context.Request.QueryString));
                return;
            }
            context.Response.StatusCode = 401;
            return;
        }

        var user = refreshTokenEntity.User;
        var isPersistent = refreshTokenEntity.IsPersistent;

        // Issue new access token and rotate refresh token (preserve Remember Me choice)
        var newAccessToken = tokenService.GenerateAccessToken(user);
        var newRefreshToken = tokenService.GenerateRefreshToken();
        await tokenService.RevokeRefreshTokenAsync(refreshToken, context.RequestAborted);
        await tokenService.SaveRefreshTokenAsync(user.Id, newRefreshToken, isPersistent, context.RequestAborted);

        SetAccessTokenCookie(context, newAccessToken, jwtOptions.Value.AccessTokenExpirationMinutes, isPersistent);
        SetRefreshTokenCookie(context, newRefreshToken, jwtOptions.Value.RefreshTokenExpirationDays, jwtOptions.Value.RefreshTokenExpirationHoursWhenNotRemembered, isPersistent);

        var principal = BuildPrincipalFromJwt(newAccessToken, jwtOptions.Value);
        context.User = principal;

        _logger.LogDebug("Refreshed tokens for user {UserName}", user.UserName);
        await _next(context);
    }

    private static ClaimsPrincipal BuildPrincipalFromJwt(string jwt, ApiDocumentationApp.Options.JwtSettings settings)
    {
        var handler = new JwtSecurityTokenHandler();
        var token = handler.ReadJwtToken(jwt);
        var claims = token.Claims.ToList();
        var identity = new ClaimsIdentity(claims, JwtBearerDefaults.AuthenticationScheme);
        return new ClaimsPrincipal(identity);
    }

    private static bool IsBrowserRequest(HttpContext context)
    {
        var accept = context.Request.Headers.Accept.ToString();
        return accept.Contains("text/html", StringComparison.OrdinalIgnoreCase);
    }

    private static void SetAccessTokenCookie(HttpContext context, string token, int expirationMinutes, bool isPersistent)
    {
        var options = new CookieOptions
        {
            HttpOnly = true,
            Secure = context.Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Path = "/"
        };
        if (isPersistent)
            options.MaxAge = TimeSpan.FromMinutes(expirationMinutes);
        context.Response.Cookies.Append(AuthConstants.AccessTokenCookieName, token, options);
    }

    private static void SetRefreshTokenCookie(HttpContext context, string token, int expirationDays, int expirationHoursWhenNotPersistent, bool isPersistent)
    {
        var options = new CookieOptions
        {
            HttpOnly = true,
            Secure = context.Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Path = "/"
        };
        if (isPersistent)
            options.MaxAge = TimeSpan.FromDays(expirationDays);
        // else: no MaxAge = session cookie, cleared when browser closes
        context.Response.Cookies.Append(AuthConstants.RefreshTokenCookieName, token, options);
    }

    private static void ClearAuthCookies(HttpContext context)
    {
        context.Response.Cookies.Delete(AuthConstants.AccessTokenCookieName, new CookieOptions { Path = "/" });
        context.Response.Cookies.Delete(AuthConstants.RefreshTokenCookieName, new CookieOptions { Path = "/" });
    }
}
