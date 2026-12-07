namespace Server.Filters;

internal class Respond404IfNoResourceAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (context.HttpContext.Metadata is null)
        {
            context.Result = new NotFoundResult();
        }
    }
}
