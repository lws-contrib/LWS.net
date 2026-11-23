using static Server.Filters.PopulateContainerAttribute;

namespace Server.Filters;

internal class PopulateContainerAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(ILwsStorage storage) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext action, ActionExecutionDelegate next)
        {
            action.HttpContext.Metadata = action.ActionArguments.TryGetValue("id", out var id)
                ? await storage.GetContainerAsync((Guid)id!, action.HttpContext.RequestAborted)
                : await storage.GetRootAsync(action.HttpContext.RequestAborted);

            await next.Invoke();
        }
    }
}
