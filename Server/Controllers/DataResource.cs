namespace Server.Controllers;

[ApiController]
[Route("data/{id:guid}")]
public class DataResource
{
    [HttpGet(Name = RouteNames.Data)]
    [PopulateDataResource(Order = 0)]
    [Respond404(Order = 1)]
    [AddLinksetLink(Order = 2)]
    [PopulateContent(Order = 3)]
    [SetActionResultFromContext(Order = 4)]
    public void Get(Guid id) { }

    [HttpHead]
    [PopulateDataResource(Order = 0)]
    [Respond404(Order = 1)]
    [AddLinksetLink(Order = 2)]
    [SetHeadResultFromContext(Order = 3)]
    public void Head(Guid id) { }

    [HttpDelete]
    [PopulateDataResource(Order = 0)]
    [Respond404(Order = 1)]
    [Respond412(Order = 2)]
    [DeleteDataResource(Order = 3)]
    public void Delete(Guid id) { }

    [HttpPut]
    [PopulateDataResource(Order = 0)]
    [Respond404(Order = 1)]
    [Respond412(Order = 2)]
    [ReplaceDataResource(Order = 3)]
    public void Put(Guid id) { }
}
