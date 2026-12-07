namespace Server.Services;

internal static class HttpContextExtensions
{
    private static readonly object MetadataKey = new();

    private static readonly object ContentKey = new();

    private static readonly object MembersKey = new();

    extension(HttpContext context)
    {
        public ResourceMetadata? Metadata
        {
            get => context.Items.TryGetValue(MetadataKey, out var value) ? value as ResourceMetadata : null;
            set => context.Items[MetadataKey] = value;
        }

        public IReadOnlyList<ResourceMetadata>? Members
        {
            get => context.Items.TryGetValue(MembersKey, out var value) ? value as IReadOnlyList<ResourceMetadata> : null;
            set => context.Items[MembersKey] = value;
        }

        public Stream? Content
        {
            get => context.Items.TryGetValue(ContentKey, out var value) ? value as Stream : null;
            set => context.Items[ContentKey] = value;
        }
    }
}
