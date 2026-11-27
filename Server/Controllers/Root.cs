namespace Server.Controllers;

[ApiController]
[Route("root")]
public class Root
{
    [HttpGet(Name = RouteNames.Root)]
    [PopulateContainer(Order = 0)]
    [Respond404(Order = 1)]
    [AddLinksetLink(Order = 2)]
    public void Get() { }

    [HttpHead]
    [PopulateContainer(Order = 0)]
    [Respond404(Order = 1)]
    [AddLinksetLink(Order = 2)]
    public void Head() { }

    [HttpPost]
    [PopulateContainer(Order = 0)]
    [Respond404(Order = 1)]
    [CreateChild(Order = 2)]
    public void Post() { }
}
