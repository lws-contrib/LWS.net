namespace Server.Filters;

/// <summary>
/// Gives a HEAD action a cheap result so that the same output formatter and
/// <see cref="ProducesAttribute"/> that serve GET produce the same Content-Type.
/// </summary>
internal class SetPlaceholderResultAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        context.Result = new PlaceholderResult();
    }

    // The formatter sets the headers; its body is discarded so that HEAD responses are empty on any server.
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
