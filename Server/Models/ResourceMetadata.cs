using Microsoft.Net.Http.Headers;

namespace Server.Models;

internal abstract record ResourceMetadata
{
    public required Guid Id { get; init; }

    public Guid? ParentId { get; init; }

    public required EntityTagHeaderValue ETag { get; init; }

    public required DateTimeOffset LastModified { get; init; }
}
