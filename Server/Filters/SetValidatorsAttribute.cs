namespace Server.Filters;

internal class SetValidatorsAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var http = context.HttpContext;
        var metadata = http.Metadata!;
        var headers = http.Response.GetTypedHeaders();

        headers.ETag = metadata.ETag;
        headers.LastModified = metadata.LastModified;
    }
}
