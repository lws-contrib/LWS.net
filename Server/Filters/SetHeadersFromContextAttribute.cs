namespace Server.Filters;

internal class SetHeadersFromContextAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var http = context.HttpContext;
        var metadata = (DataResourceMetadata)http.Metadata!;
        var headers = http.Response.GetTypedHeaders();

        http.Response.ContentType = metadata.ContentType;
        headers.ETag = metadata.ETag;
        headers.LastModified = metadata.LastModified;
    }
}
