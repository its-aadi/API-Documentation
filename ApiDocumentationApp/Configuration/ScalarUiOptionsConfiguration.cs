using ApiDocumentationApp.Services;
using Microsoft.Extensions.Options;

namespace ApiDocumentationApp.Configuration;

public class ScalarUiOptionsConfiguration : IConfigureOptions<ScalarUiOptions>
{
    private readonly IApiDocumentationConfigLoader _loader;

    public ScalarUiOptionsConfiguration(IApiDocumentationConfigLoader loader)
    {
        _loader = loader;
    }

    public void Configure(ScalarUiOptions options)
    {
        var (_, scalarUi) = _loader.Load();
        options.PageTitle = scalarUi.PageTitle;
        options.ScalarRoute = scalarUi.ScalarRoute;
        options.FaviconPath = scalarUi.FaviconPath;
        options.Theme = scalarUi.Theme;
        options.Layout = scalarUi.Layout;
        options.ForceDarkMode = scalarUi.ForceDarkMode;
        options.HideSearch = scalarUi.HideSearch;
        options.ShowOperationId = scalarUi.ShowOperationId;
        options.HideDeveloperTools = scalarUi.HideDeveloperTools;
        options.ExpandAllTags = scalarUi.ExpandAllTags;
        options.SortTagsAlphabetically = scalarUi.SortTagsAlphabetically;
        options.SortOperationsByMethod = scalarUi.SortOperationsByMethod;
        options.ProxyUrl = scalarUi.ProxyUrl;
        options.MetaTitle = scalarUi.MetaTitle;
        options.MetaDescription = scalarUi.MetaDescription;
        options.IntroHtml = scalarUi.IntroHtml;
        options.HeaderLogoPath = scalarUi.HeaderLogoPath;
        options.CustomToolbarHtml = scalarUi.CustomToolbarHtml;
    }
}
