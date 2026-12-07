using System.Text.Json.Nodes;
using Json.Patch;

namespace Server.Services;

/// <summary>Applies RFC 6902 JSON Patch documents with JsonPatch.Net.</summary>
internal static class JsonPatchRequest
{
    public const string MediaType = "application/json-patch+json";

    /// <summary>Applies <paramref name="patch"/> to a copy of <paramref name="target"/> and returns the result.</summary>
    /// <exception cref="JsonPatchException">The patch cannot be applied.</exception>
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
