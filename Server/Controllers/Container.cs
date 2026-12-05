namespace Server.Controllers;

[ApiController]
[Route("container/{id:guid}")]
public class Container
{
    [HttpGet(Name = RouteNames.Container)]
    [PopulateContainer(Order = 0)]
    [Respond404(Order = 1)]
    [PopulateMembers(Order = 2)]
    [AddTypeLink(Order = 3)]
    [AddUpLink(Order = 4)]
    [AddStorageLink(Order = 5)]
    [AddLinksetLink(Order = 6)]
    [SetContainerResult(Order = 7)]
    public void Get(Guid id) { }

    [HttpHead]
    [PopulateContainer(Order = 0)]
    [Respond404(Order = 1)]
    [AddTypeLink(Order = 2)]
    [AddUpLink(Order = 3)]
    [AddStorageLink(Order = 4)]
    [AddLinksetLink(Order = 5)]
    [SetContentType(SetContainerResultAttribute.MediaType, Order = 6)]
    public void Head(Guid id) { }

    [HttpPost]
    [PopulateContainer(Order = 0)]
    [Respond404(Order = 1)]
    [CreateChild(Order = 2)]
    public void Post(Guid id) { }

    [HttpDelete]
    [PopulateContainer(Order = 0)]
    [Respond404(Order = 1)]
    [Respond412(Order = 2)]
    [Respond409IfNotEmpty(Order = 3)]
    [DeleteContainer(Order = 4)]
    public void Delete(Guid id) { }
}
