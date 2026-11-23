namespace Server.Services;

public interface ILwsStorage
{
    Task<ContainerMetadata> GetRootAsync();

    Task<ContainerMetadata?> GetContainerAsync(Guid id);

    Task<DataResourceMetadata?> GetDataResourceAsync(Guid id);

    Task<Stream?> GetContentAsync(Guid id);

    Task<ContainerMetadata> CreateContainerAsync(Guid? parentId);

    Task<DataResourceMetadata> CreateDataResourceAsync(Guid? parentId, string contentType, Stream body, CancellationToken ct);

    Task<DataResourceMetadata?> ReplaceDataResourceAsync(Guid id, string contentType, Stream body, CancellationToken ct);

    Task<bool> HasMembersAsync(Guid id);

    Task<bool> DeleteContainerAsync(Guid id);

    Task<bool> DeleteDataResourceAsync(Guid id);
}
