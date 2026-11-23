using static Server.Filters.DeleteDataResourceAttribute;

namespace Server.Filters;

internal class DeleteDataResourceAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(ILwsStorage storage) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext action, ActionExecutionDelegate next)
        {
            var metadata = action.HttpContext.Metadata!;

            await storage.DeleteDataResourceAsync(metadata.Id, action.HttpContext.RequestAborted);

            action.Result = new NoContentResult();
        }
    }
}
