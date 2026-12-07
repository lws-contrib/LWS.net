using static Server.Filters.PopulateContentAttribute;

namespace Server.Filters;

internal class PopulateContentAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(ILwsStorage storage) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext action, ActionExecutionDelegate next)
        {
            var http = action.HttpContext;

            var content = await storage.GetContentAsync(http.Metadata!.Id, http.RequestAborted);

            if (content is not null)
            {
                http.Response.RegisterForDispose(content);
            }

            http.Content = content;

            await next.Invoke();
        }
    }
}
