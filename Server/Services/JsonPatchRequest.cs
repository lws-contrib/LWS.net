using System.Text.Json.Nodes;
using Json.Patch;

namespace Server.Services;

internal static class JsonPatchRequest
{
    public const string MediaType = "application/json-patch+json";

    public static JsonNode? Apply(JsonNode? target, JsonPatch patch)
    {
        var result = patch.Apply(target?.DeepClone());

        if (!result.IsSuccess)
        {
            var failedTest = result.Operation is { } i && i < patch.Operations.Count && patch.Operations[i].Op == OperationType.Test;
            throw new JsonPatchException(failedTest ? JsonPatchError.TestFailed : JsonPatchError.Unprocessable, result.Error ?? "The patch cannot be applied");
        }

        return result.Result;
    }
}
