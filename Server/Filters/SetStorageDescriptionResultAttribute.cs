using static Server.Filters.SetStorageDescriptionResultAttribute;

namespace Server.Filters;

internal class SetStorageDescriptionResultAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(LinkGenerator links) : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            var http = context.HttpContext;

            var description = new StorageDescription
            {
                Id = new(links.GetStorageUri(http)),
                Service = [new() { Type = "StorageRoot", ServiceEndpoint = new(links.GetRootUri(http)) }]
            };

            context.Result = new ObjectResult(description);
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}
