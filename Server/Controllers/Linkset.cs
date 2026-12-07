namespace Server.Controllers;

[ApiController]
[Route("linkset/{id:guid}")]
[Produces(LwsConstants.LinksetMediaType)]
public class Linkset
{
    [HttpGet(Name = RouteNames.Linkset)]
    [PopulateResource(Order = 0)]
    [Respond404IfNoResource(Order = 1)]
    [AddStorageLink(Order = 2)]
    [SetLinksetResult(Order = 3)]
    public void Get(Guid id) { }

    [HttpHead]
    [PopulateResource(Order = 0)]
    [Respond404IfNoResource(Order = 1)]
    [AddStorageLink(Order = 2)]
    [SetPlaceholderResult(Order = 3)]
    public void Head(Guid id) { }
}
