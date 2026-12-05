using static Server.Filters.Respond409IfNotEmptyAttribute;

namespace Server.Filters;

internal class Respond409IfNotEmptyAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(ILwsStorage storage) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext action, ActionExecutionDelegate next)
        {
            var metadata = action.HttpContext.Metadata!;

            if (await storage.HasMembersAsync(metadata.Id, action.HttpContext.RequestAborted))
            {
                action.Result = new ConflictResult();
                return;
            }

            await next.Invoke();
        }
    }
}
