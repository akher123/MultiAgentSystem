namespace MultiAgent.App.Tools.Mcp;

public sealed class McpToolDescriptor
{
    public required string Name { get; init; }

    public required string Description { get; init; }

    public required bool IsConsequential { get; init; }

    public required string InputSchema { get; init; }
}