namespace Server.Controllers;

[ApiController]
[Route("linkset/{id:guid}")]
public class Linkset
{
    [HttpGet(Name = RouteNames.Linkset)]
    [PopulateResource(Order = 0)]
    [Respond404(Order = 1)]
    [SetLinksetResult(Order = 2)]
    public void Get(Guid id) { }

    [HttpHead]
    [PopulateResource(Order = 0)]
    [Respond404(Order = 1)]
    [SetContentType("application/linkset+json", Order = 2)]
    public void Head(Guid id) { }
}
