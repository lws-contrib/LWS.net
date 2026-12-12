namespace Server.Services;

internal interface ILwsStorage
{
    Task<ContainerMetadata> GetRootAsync(CancellationToken ct);

    Task<ContainerMetadata?> GetContainerAsync(Guid id, CancellationToken ct);

    Task<DataResourceMetadata?> GetDataResourceAsync(Guid id, CancellationToken ct);

    Task<Stream?> GetContentAsync(Guid id, CancellationToken ct);

    Task<ContainerMetadata> CreateContainerAsync(Guid? parentId, CancellationToken ct);

    Task<DataResourceMetadata> CreateDataResourceAsync(Guid? parentId, string contentType, Stream body, CancellationToken ct);

    Task<DataResourceMetadata?> ReplaceDataResourceAsync(Guid id, string contentType, Stream body, CancellationToken ct);

    /// <summary>Atomically replaces a data resource's content with <paramref name="update"/> applied to its current content.</summary>
    Task<DataResourceMetadata?> UpdateDataResourceAsync(Guid id, Func<DataResourceMetadata, byte[], byte[]> update, CancellationToken ct);

    Task<IReadOnlyList<ResourceMetadata>> GetMembersAsync(Guid id, CancellationToken ct);

    Task<bool> HasMembersAsync(Guid id, CancellationToken ct);

    Task<bool> DeleteContainerAsync(Guid id, CancellationToken ct);

    Task<bool> DeleteDataResourceAsync(Guid id, CancellationToken ct);
}
