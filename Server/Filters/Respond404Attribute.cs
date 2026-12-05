using static Server.Filters.Respond404Attribute;

namespace Server.Filters;

internal class Respond404Attribute : TypeFilterAttribute<Filter>
{
    internal class Filter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.HttpContext.Metadata is null)
            {
                context.Result = new NotFoundResult();
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}
