namespace Server.Services;

internal static class DataResourceResults
{
    public static FileStreamResult Describe(Stream content, DataResourceMetadata metadata) =>
        new(content, metadata.ContentType)
        {
            EntityTag = metadata.ETag,
            LastModified = metadata.LastModified,
            EnableRangeProcessing = true
        };
}
