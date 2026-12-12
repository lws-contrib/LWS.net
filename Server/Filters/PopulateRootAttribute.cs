using static Server.Filters.PopulateRootAttribute;

namespace Server.Filters;

internal class PopulateRootAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(ILwsStorage storage) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext action, ActionExecutionDelegate next)
        {
            action.HttpContext.Metadata = await storage.GetRootAsync(action.HttpContext.RequestAborted);

            await next.Invoke();
        }
    }
}
