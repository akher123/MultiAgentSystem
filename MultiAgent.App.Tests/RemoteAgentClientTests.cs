using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MultiAgent.App.A2a;
using MultiAgent.App.Configuration;

namespace MultiAgent.App.Tests;

public class RemoteAgentClientTests
{
    [Fact]
    public async Task ExecuteAsync_maps_successful_a2a_response()
    {
        var handler = new StubHandler(_ =>
        {
            var body = JsonSerializer.Serialize(new A2aExecuteResponse
            {
                AgentName = "Research Agent",
                Success = true,
                Output = "remote-output",
                DurationMs = 12,
            });
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json"),
            };
        });

        var client = BuildClient(handler);
        var result = await client.ExecuteAsync("task");

        Assert.True(result.Success);
        Assert.Equal("remote-output", result.Output);
    }

    [Fact]
    public async Task ExecuteAsync_returns_auth_failure_on_401()
    {
        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.Unauthorized));
        var client = BuildClient(handler);
        var result = await client.ExecuteAsync("task");

        Assert.False(result.Success);
        Assert.Contains("authorization", result.ErrorMessage!, StringComparison.OrdinalIgnoreCase);
    }

    private static RemoteAgentClient BuildClient(HttpMessageHandler handler)
    {
        var services = new ServiceCollection();
        services.AddSingleton<IHttpClientFactory>(new NamedClientFactory(handler));
        var provider = services.BuildServiceProvider();

        return new RemoteAgentClient(
            "Research Agent",
            provider.GetRequiredService<IHttpClientFactory>(),
            Options.Create(new A2aOptions
            {
                Mode = "Distributed",
                BaseUrl = "http://localhost:5188",
                RemoteAgents = new Dictionary<string, bool> { ["Research Agent"] = true },
            }));
    }

    private sealed class StubHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _factory;

        public StubHandler(Func<HttpRequestMessage, HttpResponseMessage> factory) => _factory = factory;

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken) =>
            Task.FromResult(_factory(request));
    }

    private sealed class NamedClientFactory : IHttpClientFactory
    {
        private readonly HttpClient _client;

        public NamedClientFactory(HttpMessageHandler handler) =>
            _client = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5188") };

        public HttpClient CreateClient(string name) => _client;
    }
}