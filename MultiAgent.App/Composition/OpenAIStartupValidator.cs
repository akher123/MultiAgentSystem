using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MultiAgent.App.Configuration;
using MultiAgent.App.Services;

namespace MultiAgent.App.Composition;

public static class OpenAIStartupValidator
{
    public static bool TryEnsureReady(IServiceProvider provider, out string? errorMessage)
    {
        var options = provider.GetRequiredService<IOptions<OpenAIOptions>>().Value;

        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            errorMessage =
                "OpenAI API key is not configured. Set OPENAI_API_KEY or run: " +
                "dotnet user-secrets set \"OpenAI:ApiKey\" \"<your-key>\" --project MultiAgent.App";
            return false;
        }

        try
        {
            _ = provider.GetRequiredService<IOpenAIService>();
            errorMessage = null;
            return true;
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
            return false;
        }
    }
}