namespace Server.Controllers;

[ApiController]
[Route("linkset/{id:guid}")]
public class Linkset
{
    [HttpGet(Name = RouteNames.Linkset)]
    [PopulateResource(Order = 0)]
    [Respond404(Order = 1)]
    [AddStorageLink(Order = 2)]
    [SetLinksetResult(Order = 3)]
    public void Get(Guid id) { }

    [HttpHead]
    [PopulateResource(Order = 0)]
    [Respond404(Order = 1)]
    [AddStorageLink(Order = 2)]
    [SetContentType("application/linkset+json", Order = 3)]
    public void Head(Guid id) { }
}
