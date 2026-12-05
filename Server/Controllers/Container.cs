namespace Server.Controllers;

[ApiController]
[Route("container/{id:guid}")]
public class Container
{
    [HttpGet(Name = RouteNames.Container)]
    [PopulateContainer(Order = 0)]
    [Respond404(Order = 1)]
    [AddLinksetLink(Order = 2)]
    public void Get(Guid id) { }

    [HttpPost]
    [PopulateContainer(Order = 0)]
    [Respond404(Order = 1)]
    [CreateChild(Order = 2)]
    public void Post(Guid id) { }
}
