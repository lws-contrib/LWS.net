namespace Server.Models;

internal sealed record LinkTarget
{
    public required Uri Href { get; init; }
}
