using ApiDocumentationApp.Services;
using Microsoft.Extensions.Options;

namespace ApiDocumentationApp.Configuration;

public class ApiDocumentationOptionsConfiguration : IConfigureOptions<ApiDocumentationOptions>
{
    private readonly IApiDocumentationConfigLoader _loader;

    public ApiDocumentationOptionsConfiguration(IApiDocumentationConfigLoader loader)
    {
        _loader = loader;
    }

    public void Configure(ApiDocumentationOptions options)
    {
        var (loaded, _) = _loader.Load();
        options.SpecsDirectory = loaded.SpecsDirectory;
        options.RefreshOnScalarRequest = loaded.RefreshOnScalarRequest;
        options.ScalarRoute = loaded.ScalarRoute;
        options.ApiSources = loaded.ApiSources;
    }
}
