using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using MultiAgent.App.Agents;
using MultiAgent.App.Configuration;
using MultiAgent.App.Models;

namespace MultiAgent.App.A2a;

public sealed class RemoteAgentClient : IAgent
{
    public const string HttpClientName = "A2aRemoteAgents";

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly A2aOptions _options;

    public RemoteAgentClient(
        string agentName,
        IHttpClientFactory httpClientFactory,
        IOptions<A2aOptions> options)
    {
        Name = agentName;
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
    }

    public string Name { get; }

    public async Task<AgentResult> ExecuteAsync(
        string input,
        CancellationToken cancellationToken = default)
    {
        Console.WriteLine($"[{Name}] Running... (A2A remote)");

        var attempts = 0;
        var maxAttempts = Math.Max(0, _options.MaxTransportRetries) + 1;

        while (attempts < maxAttempts)
        {
            attempts++;
            try
            {
                return await ExecuteOnceAsync(input, cancellationToken);
            }
            catch (HttpRequestException) when (attempts < maxAttempts)
            {
                Console.WriteLine($"[{Name}] A2A transport retry {attempts}/{_options.MaxTransportRetries}...");
                await Task.Delay(TimeSpan.FromMilliseconds(200 * attempts), cancellationToken);
            }
            catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                return Failed($"A2A call timed out after {_options.RequestTimeoutSeconds} seconds.");
            }
        }

        return Failed("A2A transport failed after retries.");
    }

    private async Task<AgentResult> ExecuteOnceAsync(string input, CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient(HttpClientName);
        var request = new A2aExecuteRequest
        {
            CorrelationId = Guid.NewGuid(),
            TaskId = Guid.NewGuid(),
            Input = input,
        };

        using var httpRequest = new HttpRequestMessage(
            HttpMethod.Post,
            $"{_options.BaseUrl.TrimEnd('/')}/a2a/v1/agents/{Uri.EscapeDataString(Name)}/execute")
        {
            Content = JsonContent.Create(request),
        };

        if (!string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            httpRequest.Headers.TryAddWithoutValidation(A2aHeaderNames.ApiKey, _options.ApiKey);
        }

        httpRequest.Headers.TryAddWithoutValidation(A2aHeaderNames.CorrelationId, request.CorrelationId.ToString());
        httpRequest.Headers.TryAddWithoutValidation(A2aHeaderNames.TaskId, request.TaskId.ToString());

        var stopwatch = Stopwatch.StartNew();
        using var response = await client.SendAsync(httpRequest, cancellationToken);
        stopwatch.Stop();

        if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden)
        {
            return Failed("A2A authorization failed (invalid or missing API key).");
        }

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            return Failed($"A2A HTTP {(int)response.StatusCode}: {Trim(body)}");
        }

        var a2aResponse = await response.Content.ReadFromJsonAsync<A2aExecuteResponse>(
            cancellationToken: cancellationToken);

        if (a2aResponse is null)
        {
            return Failed("A2A response was empty or invalid JSON.");
        }

        Console.WriteLine(
            $"[{Name}] A2A completed in {a2aResponse.DurationMs}ms (wire {stopwatch.ElapsedMilliseconds}ms).");

        return new AgentResult
        {
            AgentName = Name,
            Output = a2aResponse.Output,
            Success = a2aResponse.Success,
            ErrorMessage = a2aResponse.ErrorMessage ?? string.Empty,
        };
    }

    private AgentResult Failed(string message) =>
        new()
        {
            AgentName = Name,
            Output = string.Empty,
            Success = false,
            ErrorMessage = message,
        };

    private static string Trim(string text) =>
        text.Length <= 200 ? text : text[..200] + "...";
}