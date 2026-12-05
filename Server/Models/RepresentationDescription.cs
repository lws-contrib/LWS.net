namespace Server.Models;

public sealed record RepresentationDescription
{
    public required string Format { get; init; }

    public required long Size { get; init; }
}
