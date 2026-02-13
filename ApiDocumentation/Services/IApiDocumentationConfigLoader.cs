using ApiDocumentation.Configuration;

namespace ApiDocumentation.Services;

public interface IApiDocumentationConfigLoader
{
    (ApiDocumentationOptions Options, ScalarUiOptions ScalarUi) Load();
}
