using static Server.Filters.SetActionResultFromContextAttribute;

namespace Server.Filters;

internal class SetActionResultFromContextAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            var http = context.HttpContext;

            if (http.Metadata is not DataResourceMetadata metadata || http.Content is not { } content)
            {
                throw new InvalidOperationException("Data resource or content is missing from context");
            }

            // FileStreamResult supports range requests & conditional requests.
            context.Result = new FileStreamResult(content, metadata.ContentType)
            {
                EntityTag = metadata.ETag,
                LastModified = metadata.LastModified,
                EnableRangeProcessing = true
            };
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}
