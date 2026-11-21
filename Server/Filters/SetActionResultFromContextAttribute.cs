namespace Server.Filters;

internal class SetActionResultFromContextAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var http = context.HttpContext;

        var metadata = (DataResourceMetadata)http.Metadata!;
        var content = http.Content!;

        // FileStreamResult supports range requests & conditional requests.
        context.Result = new FileStreamResult(content, metadata.ContentType)
        {
            EntityTag = metadata.ETag,
            LastModified = metadata.LastModified,
            EnableRangeProcessing = true
        };
    }
}
