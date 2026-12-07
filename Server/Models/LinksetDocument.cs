namespace Server.Models;

internal sealed record LinksetDocument
{
    public required IReadOnlyList<LinkContext> Linkset { get; init; }
}
