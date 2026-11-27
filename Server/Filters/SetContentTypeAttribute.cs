namespace Server.Filters;

internal class SetContentTypeAttribute(string contentType) : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        context.HttpContext.Response.ContentType = contentType;
    }
}
