using System.Text.Json.Serialization;

namespace Server.Models;

public sealed record StorageDescription
{
    [JsonPropertyName("@context")]
    public IReadOnlyList<string> Context { get; } = ["https://www.w3.org/ns/cid/v1", "https://www.w3.org/ns/lws/v1"];

    public required Uri Id { get; init; }

    public string Type { get; } = "Storage";

    public required IReadOnlyList<StorageService> Service { get; init; }
}
