namespace Server.Services;

public static class HttpContextExtensions
{
    private static readonly object metadataKey = new();

    private static readonly object contentKey = new();

    extension(HttpContext context)
    {
        public ResourceMetadata? Metadata
        {
            get => context.Items.TryGetValue(metadataKey, out var value) ? value as ResourceMetadata : null;
            set => context.Items[metadataKey] = value;
        }

        public Stream? Content
        {
            get => context.Items.TryGetValue(contentKey, out var value) ? value as Stream : null;
            set => context.Items[contentKey] = value;
        }
    }
}
