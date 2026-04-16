using System.Text;
using ApiDocumentationApp.Configuration;
using ApiDocumentationApp.Data;
using ApiDocumentationApp.Middleware;
using ApiDocumentationApp.Options;
using ApiDocumentationApp.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("ApiDocumentationDb");
if (string.IsNullOrEmpty(connectionString))
    throw new InvalidOperationException("Connection string 'ApiDocumentationDb' not found.");
// Use factory (singleton) so config loader can create contexts; provide scoped DbContext for controllers.
builder.Services.AddDbContextFactory<ApiDocumentationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddScoped<ApiDocumentationDbContext>(sp =>
    sp.GetRequiredService<IDbContextFactory<ApiDocumentationDbContext>>().CreateDbContext());

builder.Services.AddMemoryCache();
builder.Services.AddSingleton<IApiDocumentationConfigLoader, ApiDocumentationConfigLoader>();
builder.Services.AddSingleton<IConfigureOptions<ApiDocumentationOptions>, ApiDocumentationOptionsConfiguration>();
builder.Services.AddSingleton<IConfigureOptions<ScalarUiOptions>, ScalarUiOptionsConfiguration>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();
builder.Services.AddScoped<OpenApiSpecHandler>();
builder.Services.AddScoped<IProjectAccessService, ProjectAccessService>();

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(JwtSettings.SectionName));
var jwtSettings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
    ?? throw new InvalidOperationException("JwtSettings not configured.");
var key = Encoding.UTF8.GetBytes(jwtSettings.Secret);
if (key.Length < 32)
    throw new InvalidOperationException("JwtSettings:Secret must be at least 32 characters.");

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = ctx =>
            {
                ctx.Token = ctx.Request.Cookies[ApiDocumentationApp.Constants.AuthConstants.AccessTokenCookieName];
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseMiddleware<JwtRefreshMiddleware>();
app.UseAuthorization();
app.UseSession();

// Scalar docs: resolve route from DB (first active AppConfiguration)
var scalarRoute = ApiDocumentationConstants.DefaultScalarRoute;
using (var scope = app.Services.CreateScope())
{
    var loader = scope.ServiceProvider.GetRequiredService<IApiDocumentationConfigLoader>();
    try
    {
        var (opts, _) = loader.Load();
        scalarRoute = opts.GetScalarRoute();
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogWarning(ex, "Could not load config from DB for Scalar route; using default {Route}", scalarRoute);
    }
}

app.UseMiddleware<RefreshDocsMiddleware>();
app.UseMiddleware<DocsProjectAccessMiddleware>();

app.MapGet("/openapi/{name}.json", async (string name, OpenApiSpecHandler handler, CancellationToken cancellationToken) =>
{
    var (json, found) = await handler.GetSpecJsonAsync(name, cancellationToken);
    return found ? Results.Content(json!, "application/json") : Results.NotFound();
}).AllowAnonymous();

app.MapGet("/scalar-config.js", (IOptionsSnapshot<ScalarUiOptions> scalarUiSnapshot) =>
{
    var scalarUi = scalarUiSnapshot.Value;
    return Results.Content(ScalarConfigBuilder.BuildScalarConfigScript(scalarUi), "application/javascript");
}).AllowAnonymous();

var httpContextAccessor = app.Services.GetRequiredService<IHttpContextAccessor>();
app.MapScalarApiReference(scalarRoute, scalarOptions =>
{
    var context = httpContextAccessor.HttpContext;
    if (context == null) return;
    var opts = context.RequestServices.GetRequiredService<IOptionsSnapshot<ApiDocumentationOptions>>().Value;
    var ui = context.RequestServices.GetRequiredService<IOptionsSnapshot<ScalarUiOptions>>().Value;
    var route = opts.GetScalarRoute();
    // Only show documents for projects the current user has access to (set by DocsProjectAccessMiddleware)
    var accessibleSources = context.Items[DocsProjectAccessMiddleware.AccessibleApiSourcesKey] as List<ApiSourceOptions>;
    var optsFiltered = new ApiDocumentationOptions
    {
        SpecsDirectory = opts.SpecsDirectory,
        RefreshOnScalarRequest = opts.RefreshOnScalarRequest,
        ScalarRoute = opts.ScalarRoute,
        ApiSources = accessibleSources ?? new List<ApiSourceOptions>()
    };
    var map = optsFiltered.GetSwaggerUiMap();
    ScalarSetup.Apply(scalarOptions, ui, optsFiltered, map, route);
}).AllowAnonymous();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
