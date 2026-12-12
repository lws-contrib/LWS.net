using static Server.Filters.PopulateContainerAttribute;

namespace Server.Filters;

internal class PopulateContainerAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(ILwsStorage storage) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext action, ActionExecutionDelegate next)
        {
            action.HttpContext.Metadata = await storage.GetContainerAsync((Guid)action.ActionArguments["id"]!, action.HttpContext.RequestAborted);

            await next.Invoke();
        }
    }
}
