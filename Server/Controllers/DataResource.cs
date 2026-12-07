using Json.Patch;

namespace Server.Controllers;

[ApiController]
[Route("data/{id:guid}")]
public class DataResource
{
    [HttpGet(Name = RouteNames.Data)]
    [PopulateDataResource(Order = 0)]
    [Respond404IfNoResource(Order = 1)]
    [Respond412IfPreconditionFailed(Order = 2)]
    [AddTypeLink(Order = 3)]
    [AddUpLink(Order = 4)]
    [AddStorageLink(Order = 5)]
    [AddLinksetLink(Order = 6)]
    [Respond304IfNotModified(Order = 7)]
    [ClearPreconditionHeaders(Order = 8)]
    [PopulateContent(Order = 9)]
    [SetActionResultFromContext(Order = 10)]
    public void Get(Guid id) { }

    [HttpHead]
    [PopulateDataResource(Order = 0)]
    [Respond404IfNoResource(Order = 1)]
    [Respond412IfPreconditionFailed(Order = 2)]
    [AddTypeLink(Order = 3)]
    [AddUpLink(Order = 4)]
    [AddStorageLink(Order = 5)]
    [AddLinksetLink(Order = 6)]
    [Respond304IfNotModified(Order = 7)]
    [ClearPreconditionHeaders(Order = 8)]
    [SetHeadResultFromMetadata(Order = 9)]
    public void Head(Guid id) { }

    [HttpDelete]
    [PopulateDataResource(Order = 0)]
    [Respond404IfNoResource(Order = 1)]
    [Respond412IfPreconditionFailed(Order = 2)]
    [DeleteDataResource(Order = 3)]
    public void Delete(Guid id) { }

    [HttpPut]
    [PopulateDataResource(Order = 0)]
    [Respond404IfNoResource(Order = 1)]
    [Respond412IfPreconditionFailed(Order = 2)]
    [ReplaceDataResource(Order = 3)]
    public void Put(Guid id) { }

    [HttpPatch]
    [Consumes(JsonPatchApplier.MediaType)]
    [PopulateDataResource(Order = 0)]
    [Respond404IfNoResource(Order = 1)]
    [Respond412IfPreconditionFailed(Order = 2)]
    [Respond415IfNotJson(Order = 3)]
    [PopulateContent(Order = 4)]
    [Respond409IfInvalidJson(Order = 5)]
    [PatchDataResource(Order = 6)]
    public void Patch(Guid id, [FromBody] JsonPatch patch) { }
}
