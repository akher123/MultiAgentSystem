using Microsoft.Extensions.DependencyInjection;
using MultiAgent.App.Configuration;
using MultiAgent.App.Planning;
using MultiAgent.App.Services;

namespace MultiAgent.App.Composition;

public static class PlannerFactory
{
    public static IWorkflowPlanner Create(IServiceProvider services, PlannerOptions options)
    {
        if (PlannerOptions.IsOpenAi(options.Backend))
        {
            var openAi = services.GetService<IOpenAIService>()
                ?? throw new InvalidOperationException(
                    "Planner backend is OpenAI but IOpenAIService is not registered. Check API key and configuration.");
            return new AiWorkflowPlanner(openAi);
        }

        return new MockWorkflowPlanner();
    }
}