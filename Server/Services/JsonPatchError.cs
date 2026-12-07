namespace Server.Services;

internal enum JsonPatchError
{
    /// <summary>The patch document is malformed (400).</summary>
    Invalid,

    /// <summary>The patch cannot be applied to the target (422).</summary>
    Unprocessable,

    /// <summary>The resource is in a state the patch cannot apply to (409).</summary>
    Conflict,

    /// <summary>A test operation failed (409).</summary>
    TestFailed
}
