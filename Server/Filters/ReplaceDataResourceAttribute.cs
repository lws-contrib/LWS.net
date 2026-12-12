using System.Net.Mime;
using static Server.Filters.ReplaceDataResourceAttribute;

namespace Server.Filters;

internal class ReplaceDataResourceAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(ILwsStorage storage) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext action, ActionExecutionDelegate next)
        {
            var http = action.HttpContext;
            var request = http.Request;

            var metadata = http.Metadata!;

            await storage.ReplaceDataResourceAsync(
                metadata.Id,
                request.ContentType ?? MediaTypeNames.Application.Octet,
                request.Body,
                http.RequestAborted);

            action.Result = new NoContentResult();
        }
    }
}
