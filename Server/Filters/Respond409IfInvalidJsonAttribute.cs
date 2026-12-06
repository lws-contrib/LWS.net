using System.Text.Json;

namespace Server.Filters;

/// <summary>Responds 409 when the populated content is not valid JSON, so JSON Patch cannot apply to it in its current state.</summary>
internal class Respond409IfInvalidJsonAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var content = context.HttpContext.Content ?? Stream.Null;

        try
        {
            using var _ = JsonDocument.Parse(content);
        }
        catch (JsonException)
        {
            context.Result = new StatusCodeResult(StatusCodes.Status409Conflict);
        }
        finally
        {
            if (content.CanSeek)
            {
                content.Position = 0;
            }
        }
    }
}
