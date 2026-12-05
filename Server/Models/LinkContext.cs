using System.Text.Json.Serialization;

namespace Server.Models;

public sealed record LinkContext
{
    public required Uri Anchor { get; init; }

    public required IReadOnlyList<LinkTarget> Type { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<LinkTarget>? Up { get; init; }
}
