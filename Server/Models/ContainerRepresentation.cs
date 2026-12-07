using System.Text.Json.Serialization;

namespace Server.Models;

internal sealed record ContainerRepresentation
{
    [JsonPropertyName("@context")]
    public string Context { get; } = LwsConstants.ContextUri;

    public required Uri Id { get; init; }

    public string Type { get; } = "Container";

    public int TotalItems => Items.Count;

    public required IReadOnlyList<ContainedResource> Items { get; init; }
}
