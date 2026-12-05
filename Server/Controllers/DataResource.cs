namespace Server.Controllers;

[ApiController]
[Route("data/{id:guid}")]
public class DataResource
{
    [HttpGet(Name = RouteNames.Data)]
    [PopulateDataResource(Order = 0)]
    [Respond404(Order = 1)]
    [Respond412(Order = 2)]
    [AddStorageLink(Order = 3)]
    [AddLinksetLink(Order = 4)]
    [Respond304(Order = 5)]
    [ClearPreconditionHeaders(Order = 6)]
    [PopulateContent(Order = 7)]
    [SetActionResultFromContext(Order = 8)]
    public void Get(Guid id) { }

    [HttpHead]
    [PopulateDataResource(Order = 0)]
    [Respond404(Order = 1)]
    [Respond412(Order = 2)]
    [AddStorageLink(Order = 3)]
    [AddLinksetLink(Order = 4)]
    [Respond304(Order = 5)]
    [SetHeadersFromContext(Order = 6)]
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
