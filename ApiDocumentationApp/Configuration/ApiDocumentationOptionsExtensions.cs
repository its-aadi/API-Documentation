namespace ApiDocumentationApp.Configuration;

/// <summary>
/// Helpers for ApiDocumentationOptions: Scalar route, specs path, Swagger UI map.
/// </summary>
public static class ApiDocumentationOptionsExtensions
{
    public static string GetScalarRoute(this ApiDocumentationOptions options)
    {
        return string.IsNullOrWhiteSpace(options.ScalarRoute)
            ? ApiDocumentationConstants.DefaultScalarRoute
            : options.ScalarRoute.TrimEnd('/');
    }

    public static string GetSpecsDirectoryPath(this ApiDocumentationOptions options)
    {
        return Path.Combine(AppContext.BaseDirectory, options.SpecsDirectory);
    }

    public static IReadOnlyDictionary<string, string> GetSwaggerUiMap(this ApiDocumentationOptions options)
    {
        return options.ApiSources
            .Where(s => !string.IsNullOrWhiteSpace(s.Name) && !string.IsNullOrWhiteSpace(s.SwaggerUiUrl))
            .ToDictionary(s => s.Name.Trim(), s => s.SwaggerUiUrl!.Trim(), StringComparer.OrdinalIgnoreCase);
    }
}
