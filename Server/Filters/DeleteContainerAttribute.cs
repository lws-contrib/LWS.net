using static Server.Filters.DeleteContainerAttribute;

namespace Server.Filters;

internal class DeleteContainerAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(ILwsStorage storage) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext action, ActionExecutionDelegate next)
        {
            var metadata = action.HttpContext.Metadata!;

            await storage.DeleteContainerAsync(metadata.Id, action.HttpContext.RequestAborted);

            action.Result = new NoContentResult();
        }
    }
}
