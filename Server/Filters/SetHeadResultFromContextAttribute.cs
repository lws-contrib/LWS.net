namespace Server.Filters;

internal class SetHeadResultFromContextAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var http = context.HttpContext;
        var metadata = (DataResourceMetadata)http.Metadata!;
        var headers = http.Response.GetTypedHeaders();

        headers.ETag = metadata.ETag;
        headers.LastModified = metadata.LastModified;

        context.Result = new ContentResult { ContentType = metadata.ContentType };
    }
}
