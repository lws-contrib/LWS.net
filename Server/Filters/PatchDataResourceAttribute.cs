using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Json.Patch;
using static Server.Filters.PatchDataResourceAttribute;

namespace Server.Filters;

internal class PatchDataResourceAttribute : TypeFilterAttribute<Filter>
{
    internal class Filter(ILwsStorage storage) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext action, ActionExecutionDelegate next)
        {
            var http = action.HttpContext;
            var metadata = (DataResourceMetadata)http.Metadata!;

            var patch = (JsonPatch)action.ActionArguments["patch"]!;

            try
            {
                var updated = await storage.UpdateDataResourceAsync(
                    metadata.Id,
                    (_, content) =>
                    {
                        JsonNode? target;
                        try
                        {
                            target = JsonNode.Parse(content);
                        }
                        catch (JsonException)
                        {
                            throw new JsonPatchException(JsonPatchError.Conflict, "The resource is not valid JSON");
                        }

                        return Encoding.UTF8.GetBytes(JsonPatchApplier.Apply(target, patch)?.ToJsonString() ?? "null");
                    },
                    http.RequestAborted);

                if (updated is null)
                {
                    action.Result = new NotFoundResult();
                    return;
                }

                http.Response.GetTypedHeaders().ETag = updated.ETag;
                action.Result = new NoContentResult();
            }
            catch (JsonPatchException e)
            {
                action.Result = new ObjectResult(new ProblemDetails { Status = e.StatusCode, Detail = e.Message }) { StatusCode = e.StatusCode };
            }
        }
    }
}
