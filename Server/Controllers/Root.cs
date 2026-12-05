namespace Server.Controllers;

[ApiController]
[Route("root")]
public class Root
{
    [HttpGet(Name = RouteNames.Root)]
    [PopulateContainer(Order = 0)]
    [Respond404(Order = 1)]
    [PopulateMembers(Order = 2)]
    [AddTypeLink(Order = 3)]
    [AddStorageLink(Order = 4)]
    [AddLinksetLink(Order = 5)]
    [SetContainerResult(Order = 6)]
    public void Get() { }

    [HttpHead]
    [PopulateContainer(Order = 0)]
    [Respond404(Order = 1)]
    [AddTypeLink(Order = 2)]
    [AddStorageLink(Order = 3)]
    [AddLinksetLink(Order = 4)]
    [SetContentType(SetContainerResultAttribute.MediaType, Order = 5)]
    public void Head() { }

    [HttpPost]
    [PopulateContainer(Order = 0)]
    [Respond404(Order = 1)]
    [CreateChild(Order = 2)]
    public void Post() { }
}
