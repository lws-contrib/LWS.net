using Microsoft.Net.Http.Headers;

namespace Server.Filters;

/// <summary>Responds 415 when the data resource's content is not JSON, so JSON Patch cannot apply to it.</summary>
internal class Respond415IfNotJsonAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var metadata = (DataResourceMetadata)context.HttpContext.Metadata!;

        if (!IsJson(metadata.ContentType))
        {
            context.Result = new StatusCodeResult(StatusCodes.Status415UnsupportedMediaType);
        }
    }

    private static bool IsJson(string contentType) =>
        MediaTypeHeaderValue.TryParse(contentType, out var type)
            && (type.MediaType.Equals("application/json", StringComparison.OrdinalIgnoreCase)
                || type.MediaType.EndsWith("+json", StringComparison.OrdinalIgnoreCase));
}
