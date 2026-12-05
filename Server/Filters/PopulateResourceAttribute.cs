using static Server.Filters.PopulateResourceAttribute;

namespace Server.Filters;

internal class PopulateResourceAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(ILwsStorage storage) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext action, ActionExecutionDelegate next)
        {
            var id = (Guid)action.ActionArguments["id"]!;

            action.HttpContext.Metadata = await storage.GetContainerAsync(id, action.HttpContext.RequestAborted) as ResourceMetadata
                ?? await storage.GetDataResourceAsync(id, action.HttpContext.RequestAborted);

            await next.Invoke();
        }
    }
}
