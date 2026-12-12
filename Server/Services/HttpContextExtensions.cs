namespace Server.Services;

internal static class HttpContextExtensions
{
    private static readonly object metadataKey = new();

    private static readonly object contentKey = new();

    private static readonly object membersKey = new();

    extension(HttpContext context)
    {
        public ResourceMetadata? Metadata
        {
            get => context.Items.TryGetValue(metadataKey, out var value) ? value as ResourceMetadata : null;
            set => context.Items[metadataKey] = value;
        }

        public IReadOnlyList<ResourceMetadata>? Members
        {
            get => context.Items.TryGetValue(membersKey, out var value) ? value as IReadOnlyList<ResourceMetadata> : null;
            set => context.Items[membersKey] = value;
        }

        public Stream? Content
        {
            get => context.Items.TryGetValue(contentKey, out var value) ? value as Stream : null;
            set => context.Items[contentKey] = value;
        }
    }
}
