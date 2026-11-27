namespace Server.Models;

public sealed record LinksetDocument
{
    public required IReadOnlyList<LinkContext> Linkset { get; init; }
}
