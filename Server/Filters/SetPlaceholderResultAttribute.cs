namespace Server.Filters;

internal class SetPlaceholderResultAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        context.Result = new PlaceholderResult();
    }

    private sealed class PlaceholderResult() : ObjectResult(new { })
    {
        public override async Task ExecuteResultAsync(ActionContext context)
        {
            var response = context.HttpContext.Response;
            var body = response.Body;
            response.Body = Stream.Null;
            try
            {
                await base.ExecuteResultAsync(context);
            }
            finally
            {
                response.Body = body;
            }
        }
    }
}
