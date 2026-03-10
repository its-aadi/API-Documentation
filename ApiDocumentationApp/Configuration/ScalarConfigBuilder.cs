using System.Text.Json;

namespace ApiDocumentationApp.Configuration;

/// <summary>
/// Builds the scalar-config.js script (theme, layout, favicon, meta, developer tools).
/// </summary>
public static class ScalarConfigBuilder
{
    public static string BuildScalarConfigScript(ScalarUiOptions ui)
    {
        var config = BuildConfigDictionary(ui);
        return "export default " + JsonSerializer.Serialize(config) + ";";
    }

    public static Dictionary<string, object?> BuildConfigDictionary(ScalarUiOptions ui)
    {
        var config = new Dictionary<string, object?>
        {
            ["theme"] = string.IsNullOrEmpty(ui.Theme) ? "default" : ui.Theme,
            ["layout"] = ui.Layout.Equals("classic", StringComparison.OrdinalIgnoreCase) ? "classic" : "modern",
        };
        if (ui.FaviconPath is { Length: > 0 })
            config["favicon"] = ui.FaviconPath;
        if (ui.ForceDarkMode.HasValue)
            config["forceDarkModeState"] = ui.ForceDarkMode.Value ? "dark" : "light";
        if (ui.HideDeveloperTools)
            config["showDeveloperTools"] = "never";
        if (ui.MetaTitle is { Length: > 0 } || ui.MetaDescription is { Length: > 0 })
            config["metaData"] = new Dictionary<string, string?>
            {
                ["title"] = ui.MetaTitle,
                ["description"] = ui.MetaDescription
            };
        return config;
    }
}
