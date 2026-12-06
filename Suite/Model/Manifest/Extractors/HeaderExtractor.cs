namespace Model.Manifest.Extractors;

public partial class HeaderExtractor
{
    protected override async Task<object> Extract(Context context, HttpResponseMessage response)
    {
        var value = response.Headers.NonValidated.TryGetValues(HeaderName, out var responseValues)
            ? responseValues.ToArray()
            : response.Content.Headers.NonValidated.TryGetValues(HeaderName, out var contentValues)
                ? contentValues.ToArray()
                : throw new InvalidOperationException($"Response has no header [{HeaderName}]");

        context.Log<HeaderExtractor>("Extract: [{HeaderName}] = [{Value}]", HeaderName, value);

        return value;
    }
}
