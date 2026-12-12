namespace Server.Controllers;

[ApiController]
[Route("container/{id:guid}")]
[Produces(SetContainerResultAttribute.MediaType)]
public class Container
{
    [HttpGet(Name = RouteNames.Container)]
    [PopulateContainer(Order = 0)]
    [Respond404IfNoResource(Order = 1)]
    [Respond412IfPreconditionFailed(Order = 2)]
    [AddTypeLink(Order = 3)]
    [AddUpLink(Order = 4)]
    [AddStorageLink(Order = 5)]
    [AddLinksetLink(Order = 6)]
    [Respond304IfNotModified(Order = 7)]
    [SetValidators(Order = 8)]
    [PopulateMembers(Order = 9)]
    [SetContainerResult(Order = 10)]
    public void Get(Guid id) { }

    [HttpHead]
    [PopulateContainer(Order = 0)]
    [Respond404IfNoResource(Order = 1)]
    [Respond412IfPreconditionFailed(Order = 2)]
    [AddTypeLink(Order = 3)]
    [AddUpLink(Order = 4)]
    [AddStorageLink(Order = 5)]
    [AddLinksetLink(Order = 6)]
    [Respond304IfNotModified(Order = 7)]
    [SetValidators(Order = 8)]
    [SetPlaceholderResult(Order = 9)]
    public void Head(Guid id) { }

    [HttpPost]
    [PopulateContainer(Order = 0)]
    [Respond404IfNoResource(Order = 1)]
    [CreateChild(Order = 2)]
    [AddTypeLink(Order = 3)]
    [AddUpLink(Order = 4)]
    [AddLinksetLink(Order = 5)]
    [SetCreatedResult(Order = 6)]
    public void Post(Guid id) { }

    [HttpDelete]
    [PopulateContainer(Order = 0)]
    [Respond404IfNoResource(Order = 1)]
    [Respond412IfPreconditionFailed(Order = 2)]
    [Respond409IfNotEmpty(Order = 3)]
    [DeleteContainer(Order = 4)]
    public void Delete(Guid id) { }
}
