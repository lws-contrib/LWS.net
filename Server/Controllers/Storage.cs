namespace Server.Controllers;

[ApiController]
[Route("storage")]
[Produces(LwsConstants.CidMediaType)]
public class Storage
{
    [HttpGet(Name = RouteNames.Storage)]
    [AddStorageLink(Order = 0)]
    [SetStorageDescriptionResult(Order = 1)]
    public void Get() { }

    [HttpHead]
    [AddStorageLink(Order = 0)]
    [SetPlaceholderResult(Order = 1)]
    public void Head() { }
}
