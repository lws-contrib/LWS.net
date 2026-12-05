using static Server.Filters.PopulateMembersAttribute;

namespace Server.Filters;

internal class PopulateMembersAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(ILwsStorage storage) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext action, ActionExecutionDelegate next)
        {
            var http = action.HttpContext;

            http.Members = await storage.GetMembersAsync(http.Metadata!.Id, http.RequestAborted);

            await next.Invoke();
        }
    }
}
