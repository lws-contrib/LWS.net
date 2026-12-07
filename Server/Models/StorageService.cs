namespace Server.Models;

internal sealed record StorageService
{
    public required string Type { get; init; }

    public required Uri ServiceEndpoint { get; init; }
}
