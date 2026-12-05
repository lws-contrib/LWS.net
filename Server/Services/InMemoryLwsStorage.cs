using System.Collections.Concurrent;
using System.Security.Cryptography;
using Microsoft.Net.Http.Headers;

namespace Server.Services;

public class InMemoryLwsStorage : ILwsStorage
{
    private readonly ConcurrentDictionary<Guid, ContainerMetadata> containers = [];
    private readonly ConcurrentDictionary<Guid, DataResourceMetadata> dataResources = [];
    private readonly ConcurrentDictionary<Guid, byte[]> contents = [];

    private readonly object gate = new();

    private readonly Guid rootId = Guid.NewGuid();

    public InMemoryLwsStorage()
    {
        containers[rootId] = new ContainerMetadata
        {
            Id = rootId,
            ETag = ETagOf(rootId.ToByteArray()),
            LastModified = DateTimeOffset.UtcNow
        };
    }

    public Task<ContainerMetadata> GetRootAsync(CancellationToken ct) => Task.FromResult(containers[rootId]);

    public Task<ContainerMetadata?> GetContainerAsync(Guid id, CancellationToken ct)
    {
        containers.TryGetValue(id, out var container);
        return Task.FromResult(container);
    }

    public Task<DataResourceMetadata?> GetDataResourceAsync(Guid id, CancellationToken ct)
    {
        dataResources.TryGetValue(id, out var dataResource);
        return Task.FromResult(dataResource);
    }

    public Task<Stream?> GetContentAsync(Guid id, CancellationToken ct)
    {
        contents.TryGetValue(id, out var content);
        return Task.FromResult(content is not null ? new MemoryStream(content) : null as Stream);
    }

    public Task<ContainerMetadata> CreateContainerAsync(Guid? parentId, CancellationToken ct)
    {
        var id = Guid.NewGuid();
        var container = new ContainerMetadata
        {
            Id = id,
            ParentId = parentId,
            ETag = ETagOf(id.ToByteArray()),
            LastModified = DateTimeOffset.UtcNow
        };

        if (!containers.TryAdd(id, container))
        {
            throw new InvalidOperationException($"Container {id} already exists");
        }

        return Task.FromResult(container);
    }

    public async Task<DataResourceMetadata> CreateDataResourceAsync(Guid? parentId, string contentType, Stream body, CancellationToken ct)
    {
        using var stream = new MemoryStream();
        await body.CopyToAsync(stream, ct);
        var bytes = stream.ToArray();

        var dataResource = new DataResourceMetadata
        {
            Id = Guid.NewGuid(),
            ParentId = parentId,
            ContentType = contentType,
            ETag = ETagOf(bytes),
            LastModified = DateTimeOffset.UtcNow
        };

        if (!contents.TryAdd(dataResource.Id, bytes) || !dataResources.TryAdd(dataResource.Id, dataResource))
        {
            throw new InvalidOperationException($"Data resource {dataResource.Id} already exists");
        }

        return dataResource;
    }

    public async Task<DataResourceMetadata?> ReplaceDataResourceAsync(Guid id, string contentType, Stream body, CancellationToken ct)
    {
        using var stream = new MemoryStream();
        await body.CopyToAsync(stream, ct);
        var bytes = stream.ToArray();

        lock (gate)
        {
            if (!dataResources.TryGetValue(id, out var existing))
            {
                return null;
            }

            var replacement = existing with
            {
                ContentType = contentType,
                ETag = ETagOf(bytes),
                LastModified = DateTimeOffset.UtcNow
            };

            contents[id] = bytes;
            dataResources[id] = replacement;

            return replacement;
        }
    }

    public Task<bool> HasMembersAsync(Guid id, CancellationToken ct)
    {
        lock (gate)
        {
            return Task.FromResult(
                containers.Values.Any(container => container.ParentId == id)
                || dataResources.Values.Any(dataResource => dataResource.ParentId == id));
        }
    }

    public Task<bool> DeleteContainerAsync(Guid id, CancellationToken ct)
    {
        lock (gate)
        {
            return Task.FromResult(id != rootId && containers.TryRemove(id, out _));
        }
    }

    public Task<bool> DeleteDataResourceAsync(Guid id, CancellationToken ct)
    {
        lock (gate)
        {
            var removed = dataResources.TryRemove(id, out _);
            contents.TryRemove(id, out _);

            return Task.FromResult(removed);
        }
    }

    private static EntityTagHeaderValue ETagOf(byte[] bytes) =>
        new($"\"{Convert.ToHexString(SHA256.HashData(bytes))}\"");
}
