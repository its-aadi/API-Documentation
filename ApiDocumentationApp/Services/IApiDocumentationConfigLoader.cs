using ApiDocumentationApp.Configuration;

namespace ApiDocumentationApp.Services;

/// <summary>
/// Loads API documentation and Scalar UI options from the database.
/// </summary>
public interface IApiDocumentationConfigLoader
{
    (ApiDocumentationOptions Options, ScalarUiOptions ScalarUi) Load();
}
