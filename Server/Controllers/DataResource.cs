namespace Server.Controllers;

[ApiController]
[Route("data/{id:guid}")]
public class DataResource
{
    [HttpGet(Name = RouteNames.Data)]
    [PopulateDataResource(Order = 0)]
    [Respond404(Order = 1)]
    [SetActionResultFromContext(Order = 2)]
    public void Get(Guid id) { }
}
