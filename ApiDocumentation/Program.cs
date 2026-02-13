using ApiDocumentation.Configuration;
using ApiDocumentation.Data;
using ApiDocumentation.HostedServices;
using ApiDocumentation.Middleware;
using ApiDocumentation.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContextFactory<ApiDocumentationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ApiDocumentationDb")));
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<IApiDocumentationConfigLoader, ApiDocumentationConfigLoader>();
builder.Services.AddSingleton<IConfigureOptions<ApiDocumentationOptions>, ApiDocumentationOptionsConfiguration>();
builder.Services.AddSingleton<IConfigureOptions<ScalarUiOptions>, ScalarUiOptionsConfiguration>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();
builder.Services.AddSingleton<IOpenApiRefreshService, OpenApiRefreshService>();
builder.Services.AddHostedService<StartupRefreshHostedService>();

var app = builder.Build();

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
        logger.LogWarning(ex, "Could not load config from DB for bootstrap; using default route.");
    }
}

app.UseStaticFiles();
app.UseMiddleware<RefreshDocsMiddleware>();

app.MapGet("/openapi/{name}.json", (string name, IOptionsSnapshot<ApiDocumentationOptions> optionsSnapshot) =>
{
    var options = optionsSnapshot.Value;
    var specsDir = options.GetSpecsDirectoryPath();
    var (json, found) = OpenApiSpecHandler.GetSpecJson(name, options.ApiSources, specsDir);
    return found ? Results.Content(json, "application/json") : Results.NotFound();
}).AllowAnonymous();

app.MapGet("/scalar-config.js", (IOptionsSnapshot<ScalarUiOptions> scalarUiSnapshot) =>
{
    var scalarUi = scalarUiSnapshot.Value;
    return Results.Content(ScalarConfigBuilder.BuildScalarConfigScript(scalarUi), "application/javascript");
}).AllowAnonymous();

app.MapGet("/openapi/swagger-ui-map.json", (IOptionsSnapshot<ApiDocumentationOptions> optionsSnapshot) =>
{
    var swaggerUiMap = optionsSnapshot.Value.GetSwaggerUiMap();
    return Results.Json(swaggerUiMap);
}).AllowAnonymous();

var httpContextAccessor = app.Services.GetRequiredService<IHttpContextAccessor>();

app.MapScalarApiReference(scalarRoute, scalarOptions =>
{
    var context = httpContextAccessor.HttpContext;
    if (context == null)
        return;
    var opts = context.RequestServices.GetRequiredService<IOptionsSnapshot<ApiDocumentationOptions>>().Value;
    var ui = context.RequestServices.GetRequiredService<IOptionsSnapshot<ScalarUiOptions>>().Value;
    var map = opts.GetSwaggerUiMap();
    var route = opts.GetScalarRoute();
    ScalarSetup.Apply(scalarOptions, ui, opts, map, route);
}).AllowAnonymous();

app.Run();
