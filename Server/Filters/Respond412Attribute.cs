using Microsoft.Net.Http.Headers;

namespace Server.Filters;

internal class Respond412Attribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var http = context.HttpContext;

        var metadata = http.Metadata!;

        var ifMatch = http.Request.GetTypedHeaders().IfMatch;

        if (ifMatch.Count == 0 || ifMatch.Any(tag => tag.Equals(EntityTagHeaderValue.Any) || tag.Compare(metadata.ETag, useStrongComparison: true)))
        {
            return;
        }

        context.Result = new StatusCodeResult(StatusCodes.Status412PreconditionFailed);
    }
}
