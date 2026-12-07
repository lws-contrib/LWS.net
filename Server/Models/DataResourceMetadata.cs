namespace Server.Models;

internal sealed record DataResourceMetadata : ResourceMetadata
{
    public required string ContentType { get; init; }

    public required long Size { get; init; }
}
