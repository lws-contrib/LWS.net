namespace Server.Controllers;

[ApiController]
[Route("storage")]
public class Storage
{
    [HttpGet(Name = RouteNames.Storage)]
    [AddStorageLink(Order = 0)]
    [SetStorageDescriptionResult(Order = 1)]
    public void Get() { }

    [HttpHead]
    [AddStorageLink(Order = 0)]
    [SetContentType("application/cid", Order = 1)]
    public void Head() { }
}
