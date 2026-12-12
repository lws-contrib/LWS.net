namespace Server.Filters;

internal class SetDataResourceResultAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var http = context.HttpContext;

        context.Result = DataResourceResults.Describe(http.Content!, (DataResourceMetadata)http.Metadata!);
    }
}
