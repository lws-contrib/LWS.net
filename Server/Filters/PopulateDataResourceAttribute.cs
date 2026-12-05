using static Server.Filters.PopulateDataResourceAttribute;

namespace Server.Filters;

internal class PopulateDataResourceAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(ILwsStorage storage) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext action, ActionExecutionDelegate next)
        {
            var id = (Guid)action.ActionArguments["id"]!;

            action.HttpContext.Metadata = await storage.GetDataResourceAsync(id, action.HttpContext.RequestAborted);

            await next.Invoke();
        }
    }
}
