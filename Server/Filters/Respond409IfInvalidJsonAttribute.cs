using System.Text.Json;

namespace Server.Filters;

internal class Respond409IfInvalidJsonAttribute : ActionFilterAttribute
{
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var content = context.HttpContext.Content ?? Stream.Null;

        try
        {
            using var _ = await JsonDocument.ParseAsync(content, cancellationToken: context.HttpContext.RequestAborted);
        }
        catch (JsonException)
        {
            context.Result = new StatusCodeResult(StatusCodes.Status409Conflict);
            return;
        }
        finally
        {
            if (content.CanSeek)
            {
                content.Position = 0;
            }
        }

        await next.Invoke();
    }
}
