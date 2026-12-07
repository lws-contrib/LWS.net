using System.Text.Json.Serialization;

namespace Server.Models;

internal sealed record ContainedResource
{
    public required Uri Id { get; init; }

    public required string Type { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<RepresentationDescription>? Representations { get; init; }

    public required DateTimeOffset Modified { get; init; }
}
