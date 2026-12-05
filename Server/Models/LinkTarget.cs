namespace Server.Models;

public sealed record LinkTarget
{
    public required Uri Href { get; init; }
}
