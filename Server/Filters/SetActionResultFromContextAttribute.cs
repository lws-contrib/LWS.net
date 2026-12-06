namespace Server.Filters;

internal class SetActionResultFromContextAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var http = context.HttpContext;

        context.Result = Describe(http.Content!, (DataResourceMetadata)http.Metadata!);
    }

    // FileStreamResult supports range requests & conditional requests, and skips the body for HEAD.
    internal static FileStreamResult Describe(Stream content, DataResourceMetadata metadata) =>
        new(content, metadata.ContentType)
        {
            EntityTag = metadata.ETag,
            LastModified = metadata.LastModified,
            EnableRangeProcessing = true
        };
}
