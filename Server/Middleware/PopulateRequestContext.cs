namespace Server.Middleware;

public class PopulateRequestContext(ILwsStorage storage, RequestContext request) : IMiddleware
{
    async Task IMiddleware.InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var segment = context.Request.Path.Value?.Trim('/');
        request.Metadata = Guid.TryParse(segment, out var id)
            ? await storage.GetContainerAsync(id) ?? await storage.GetDataResourceAsync(id) as ResourceMetadata
            : null;

        await next(context);
    }
}
