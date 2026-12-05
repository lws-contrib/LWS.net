using static Server.Filters.CreateResourceAttribute;

namespace Server.Filters;

internal class CreateResourceAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(ILwsStorage service, RequestContext context) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext action, ActionExecutionDelegate next)
        {
            context.Metadata = await service.CreateDataResourceAsync(
                null,
                action.HttpContext.Request.ContentType!,
                action.HttpContext.Request.Body,
                action.HttpContext.RequestAborted);

            await next.Invoke();
        }
    }
}
