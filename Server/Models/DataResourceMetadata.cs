namespace Server.Models;

public sealed record DataResourceMetadata : ResourceMetadata
{
    public required string ContentType { get; init; }
}
