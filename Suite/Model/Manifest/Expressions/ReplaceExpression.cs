namespace Model.Manifest.Expressions;

public partial class ReplaceExpression
{
    public override async Task<object> Evaluate(Context context)
    {
        var source = await In.Evaluate(context) as string ?? throw new InvalidOperationException("In is not a string.");
        var find = await Replace.Evaluate(context) as string ?? throw new InvalidOperationException("Replace is not a string.");
        var replacement = await With.Evaluate(context) as string ?? throw new InvalidOperationException("With is not a string.");

        var result = source.Replace(find, replacement, StringComparison.Ordinal);

        context.Log<ReplaceExpression>("Evaluate: replace = [{Replace}], with = [{With}], in = [{In}], result = [{Result}]", find, replacement, source, result);

        return result;
    }
}
