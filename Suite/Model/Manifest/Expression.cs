namespace Model.Manifest;

public abstract partial class Expression
{
    public abstract Task<object> Evaluate(Context context);
}
