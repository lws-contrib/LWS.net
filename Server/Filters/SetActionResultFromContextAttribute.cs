namespace Server.Filters;

internal class SetActionResultFromContextAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var http = context.HttpContext;

        context.Result = DataResourceResults.Describe(http.Content!, (DataResourceMetadata)http.Metadata!);
    }
}
