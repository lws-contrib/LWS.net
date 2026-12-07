namespace Server.Services;

internal sealed class JsonPatchException(JsonPatchError error, string message) : Exception(message)
{
    public JsonPatchError Error { get; } = error;

    public int StatusCode => Error switch
    {
        JsonPatchError.Invalid => StatusCodes.Status400BadRequest,
        JsonPatchError.TestFailed or JsonPatchError.Conflict => StatusCodes.Status409Conflict,
        _ => StatusCodes.Status422UnprocessableEntity
    };
}
