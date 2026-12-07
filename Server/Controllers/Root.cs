namespace Server.Controllers;

[ApiController]
[Route("root")]
[Produces(SetContainerResultAttribute.MediaType)]
public class Root
{
    [HttpGet(Name = RouteNames.Root)]
    [PopulateContainer(Order = 0)]
    [Respond404(Order = 1)]
    [Respond412(Order = 2)]
    [AddTypeLink(Order = 3)]
    [AddStorageLink(Order = 4)]
    [AddLinksetLink(Order = 5)]
    [Respond304(Order = 6)]
    [SetValidators(Order = 7)]
    [PopulateMembers(Order = 8)]
    [SetContainerResult(Order = 9)]
    public void Get() { }

    [HttpHead]
    [PopulateContainer(Order = 0)]
    [Respond404(Order = 1)]
    [Respond412(Order = 2)]
    [AddTypeLink(Order = 3)]
    [AddStorageLink(Order = 4)]
    [AddLinksetLink(Order = 5)]
    [Respond304(Order = 6)]
    [SetValidators(Order = 7)]
    [SetPlaceholderResult(Order = 8)]
    public void Head() { }

    [HttpPost]
    [PopulateContainer(Order = 0)]
    [Respond404(Order = 1)]
    [CreateChild(Order = 2)]
    [AddTypeLink(Order = 3)]
    [AddUpLink(Order = 4)]
    [AddLinksetLink(Order = 5)]
    [SetCreatedResult(Order = 6)]
    public void Post() { }
}
