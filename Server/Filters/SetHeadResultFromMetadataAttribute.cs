namespace Server.Filters;

internal class SetHeadResultFromMetadataAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var metadata = (DataResourceMetadata)context.HttpContext.Metadata!;

        // The stream is never read for HEAD; only its length is used for Content-Length.
        context.Result = SetActionResultFromContextAttribute.Describe(new MetadataOnlyStream(metadata.Size), metadata);
    }

    private sealed class MetadataOnlyStream(long length) : Stream
    {
        public override long Length => length;
        public override bool CanRead => true;
        public override bool CanSeek => true;
        public override bool CanWrite => false;
        public override long Position { get; set; }
        public override int Read(byte[] buffer, int offset, int count) => 0;
        public override long Seek(long offset, SeekOrigin origin) => Position = origin switch
        {
            SeekOrigin.Begin => offset,
            SeekOrigin.Current => Position + offset,
            _ => length + offset
        };
        public override void Flush() { }
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }
}
