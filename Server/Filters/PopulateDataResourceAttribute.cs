using static Server.Filters.PopulateDataResourceAttribute;

namespace Server.Filters;

internal class PopulateDataResourceAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(ILwsStorage storage) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext action, ActionExecutionDelegate next)
        {
            var id = (Guid)action.ActionArguments["id"]!;
            var metadata = await storage.GetDataResourceAsync(id, action.HttpContext.RequestAborted);
            var content = metadata is null ? null : await storage.GetContentAsync(id, action.HttpContext.RequestAborted);

            if (metadata is not null && content is not null)
            {
                action.HttpContext.Metadata = metadata;
                action.HttpContext.Content = content;
            }

            await next.Invoke();
        }
    }
}
