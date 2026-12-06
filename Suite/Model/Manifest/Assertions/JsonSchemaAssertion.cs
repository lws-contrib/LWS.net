using System.Text.Json;
using Json.Schema;

namespace Model.Manifest.Assertions;

public partial class JsonSchemaAssertion
{
    private static readonly BuildOptions BuildOptions = new() { Dialect = Dialect.Draft202012 };

    private static readonly EvaluationOptions EvaluationOptions = new() { OutputFormat = OutputFormat.List, IncludeApplicatorErrors = false, RequireFormatValidation = false };

    protected internal override async Task<Result> ExecuteInternal(object input, Context context)
    {
        var actual = input as string ?? throw new InvalidOperationException("Input is not a string.");
        var expected = await Schema.Evaluate(context) as string ?? throw new InvalidOperationException("Value of schema is not a string.");

        JsonDocument instance;
        try
        {
            instance = JsonDocument.Parse(actual);
        }
        catch (JsonException exception)
        {
            return new Result { Outcome = "Fail", Info = $"Input is not valid JSON: {exception.Message}" };
        }

        using var _ = instance;

        JsonSchema schema;
        try
        {
            schema = JsonSchema.FromText(expected, BuildOptions);
        }
        catch (Exception exception) when (exception is JsonException or JsonSchemaException)
        {
            throw new InvalidOperationException("Value of schema is not a valid JSON Schema.", exception);
        }

        var results = schema.Evaluate(instance.RootElement, EvaluationOptions);
        if (results.IsValid)
        {
            return new Result { Outcome = "Pass", Info = "Input conforms to the schema." };
        }

        var failures = (results.Details ?? [])
            .Where(detail => detail.Errors is { Count: > 0 })
            .Select(detail => $"{detail.InstanceLocation}: {string.Join(" ", detail.Errors!.Values)}");
        return new Result { Outcome = "Fail", Info = string.Join("\n", failures) };
    }
}
