using System.Collections.Concurrent;
using System.Security.Cryptography;
using Microsoft.Net.Http.Headers;

namespace Server.Services;

internal sealed class InMemoryLwsStorage : ILwsStorage
{
    private readonly ConcurrentDictionary<Guid, ContainerMetadata> containers = [];
    private readonly ConcurrentDictionary<Guid, DataResourceMetadata> dataResources = [];
    private readonly ConcurrentDictionary<Guid, byte[]> contents = [];

    private readonly object gate = new();

    private long version;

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

    Task<ContainerMetadata> ILwsStorage.GetRootAsync(CancellationToken ct) => Task.FromResult(containers[rootId]);

    Task<ContainerMetadata?> ILwsStorage.GetContainerAsync(Guid id, CancellationToken ct)
    {
        containers.TryGetValue(id, out var container);
        return Task.FromResult(container);
    }

    Task<DataResourceMetadata?> ILwsStorage.GetDataResourceAsync(Guid id, CancellationToken ct)
    {
        dataResources.TryGetValue(id, out var dataResource);
        return Task.FromResult(dataResource);
    }

    Task<Stream?> ILwsStorage.GetContentAsync(Guid id, CancellationToken ct)
    {
        contents.TryGetValue(id, out var content);
        return Task.FromResult(content is not null ? new MemoryStream(content) : null as Stream);
    }

    Task<ContainerMetadata> ILwsStorage.CreateContainerAsync(Guid? parentId, CancellationToken ct)
    {
        var id = Guid.NewGuid();
        var container = new ContainerMetadata
        {
            Id = id,
            ParentId = parentId,
            ETag = ETagOf(id.ToByteArray()),
            LastModified = DateTimeOffset.UtcNow
        };

        lock (gate)
        {
            if (!containers.TryAdd(id, container))
            {
                throw new InvalidOperationException($"Container {id} already exists");
            }

            Touch(parentId);
        }

        return Task.FromResult(container);
    }

    async Task<DataResourceMetadata> ILwsStorage.CreateDataResourceAsync(Guid? parentId, string contentType, Stream body, CancellationToken ct)
    {
        using var stream = new MemoryStream();
        await body.CopyToAsync(stream, ct);
        var bytes = stream.ToArray();

        var dataResource = new DataResourceMetadata
        {
            Id = Guid.NewGuid(),
            ParentId = parentId,
            ContentType = contentType,
            Size = bytes.Length,
            ETag = ETagOf(bytes),
            LastModified = DateTimeOffset.UtcNow
        };

        lock (gate)
        {
            if (!contents.TryAdd(dataResource.Id, bytes) || !dataResources.TryAdd(dataResource.Id, dataResource))
            {
                throw new InvalidOperationException($"Data resource {dataResource.Id} already exists");
            }

            Touch(parentId);
        }

        return dataResource;
    }

    async Task<DataResourceMetadata?> ILwsStorage.ReplaceDataResourceAsync(Guid id, string contentType, Stream body, CancellationToken ct)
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
                Size = bytes.Length,
                ETag = ETagOf(bytes),
                LastModified = DateTimeOffset.UtcNow
            };

            contents[id] = bytes;
            dataResources[id] = replacement;

            Touch(existing.ParentId);

            return replacement;
        }
    }

    Task<DataResourceMetadata?> ILwsStorage.UpdateDataResourceAsync(Guid id, Func<DataResourceMetadata, byte[], byte[]> update, CancellationToken ct)
    {
        lock (gate)
        {
            if (!dataResources.TryGetValue(id, out var existing))
            {
                return Task.FromResult<DataResourceMetadata?>(null);
            }

            var bytes = update(existing, contents[id]);

            var replacement = existing with
            {
                Size = bytes.Length,
                ETag = ETagOf(bytes),
                LastModified = DateTimeOffset.UtcNow
            };

            contents[id] = bytes;
            dataResources[id] = replacement;

            Touch(existing.ParentId);

            return Task.FromResult<DataResourceMetadata?>(replacement);
        }
    }

    Task<IReadOnlyList<ResourceMetadata>> ILwsStorage.GetMembersAsync(Guid id, CancellationToken ct)
    {
        lock (gate)
        {
            return Task.FromResult<IReadOnlyList<ResourceMetadata>>([
                .. containers.Values.Where(container => container.ParentId == id),
                .. dataResources.Values.Where(dataResource => dataResource.ParentId == id)
            ]);
        }
    }

    Task<bool> ILwsStorage.HasMembersAsync(Guid id, CancellationToken ct)
    {
        lock (gate)
        {
            return Task.FromResult(
                containers.Values.Any(container => container.ParentId == id)
                || dataResources.Values.Any(dataResource => dataResource.ParentId == id));
        }
    }

    Task<bool> ILwsStorage.DeleteContainerAsync(Guid id, CancellationToken ct)
    {
        lock (gate)
        {
            if (id == rootId || !containers.TryRemove(id, out var removed))
            {
                return Task.FromResult(false);
            }

            Touch(removed.ParentId);

            return Task.FromResult(true);
        }
    }

    Task<bool> ILwsStorage.DeleteDataResourceAsync(Guid id, CancellationToken ct)
    {
        lock (gate)
        {
            if (!dataResources.TryRemove(id, out var removed))
            {
                return Task.FromResult(false);
            }

            contents.TryRemove(id, out _);
            Touch(removed.ParentId);

            return Task.FromResult(true);
        }
    }

    private static EntityTagHeaderValue ETagOf(byte[] bytes) =>
        new($"\"{Convert.ToHexString(SHA256.HashData(bytes))}\"");

    private void Touch(Guid? containerId)
    {
        if (containerId is { } id)
        {
            containers[id] = containers[id] with
            {
                ETag = ETagOf([.. id.ToByteArray(), .. BitConverter.GetBytes(++version)]),
                LastModified = DateTimeOffset.UtcNow
            };
        }
    }
}
