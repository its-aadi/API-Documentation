using Scalar.AspNetCore;

namespace ApiDocumentationApp.Configuration;

/// <summary>
/// Applies Scalar options: title, theme, layout, header content (custom toolbar, intro), and document list.
/// </summary>
public static class ScalarSetup
{
    public static void Apply(
        ScalarOptions scalarOptions,
        ScalarUiOptions ui,
        ApiDocumentationOptions options,
        IReadOnlyDictionary<string, string> swaggerUiMap,
        string scalarRoute)
    {
        scalarOptions.WithTitle(ui.PageTitle);
        if (!string.IsNullOrEmpty(ui.ProxyUrl))
            scalarOptions.WithProxy(ui.ProxyUrl);
        scalarOptions.WithJavaScriptConfiguration("/scalar-config.js");
        if (ui.HideSearch) scalarOptions.HideSearch();
        if (ui.ShowOperationId) scalarOptions.ShowOperationId();
        if (ui.ExpandAllTags) scalarOptions.ExpandAllTags();
        if (ui.SortTagsAlphabetically) scalarOptions.SortTagsAlphabetically();
        if (ui.SortOperationsByMethod) scalarOptions.SortOperationsByMethod();
        if (ui.Layout.Equals("classic", StringComparison.OrdinalIgnoreCase))
            scalarOptions.WithClassicLayout();
        if (ui.ForceDarkMode == true)
            scalarOptions.ForceDarkMode();
        if (!string.IsNullOrWhiteSpace(ui.HeaderLogoPath))
        {
            var src = ui.HeaderLogoPath!.Trim().Replace("\\", "\\\\").Replace("\"", "&quot;");
            var logoHtml = $"""
                <div style="position:relative;height:0;overflow:visible;">
                    <div style="position:fixed;top:0;left:290px;right:0;z-index:9999;display:flex;justify-content:flex-end;align-items:center;padding:0.5rem 1rem;background:var(--scalar-background-1);border-bottom:1px solid var(--scalar-border-color);box-shadow:0 1px 3px rgba(0,0,0,0.06);">
                        <img src="{src}" alt="Logo" style="height:44px;width:auto;display:block;" />
                    </div>
                </div>
                """;
            scalarOptions.AddHeaderContent(logoHtml);
        }
        if (!string.IsNullOrWhiteSpace(ui.CustomToolbarHtml))
            scalarOptions.AddHeaderContent(ui.CustomToolbarHtml.Trim());
        if (!string.IsNullOrWhiteSpace(ui.IntroHtml))
            scalarOptions.AddHeaderContent(ui.IntroHtml.Trim());

        foreach (var source in options.ApiSources)
        {
            if (string.IsNullOrWhiteSpace(source.Name)) continue;
            var docName = source.Name.Trim();
            var title = string.IsNullOrWhiteSpace(source.Title) ? docName : source.Title;
            scalarOptions.AddDocument(docName, title, $"/openapi/{docName}.json");
        }
    }
}
