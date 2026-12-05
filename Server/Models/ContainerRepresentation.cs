using System.Text.Json.Serialization;

namespace Server.Models;

public sealed record ContainerRepresentation
{
    [JsonPropertyName("@context")]
    public string Context { get; } = "https://www.w3.org/ns/lws/v1";

    public required Uri Id { get; init; }

    public string Type { get; } = "Container";

    public int TotalItems => Items.Count;

    public required IReadOnlyList<ContainedResource> Items { get; init; }
}
