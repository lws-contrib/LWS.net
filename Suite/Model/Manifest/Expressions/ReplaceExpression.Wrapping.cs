namespace Model.Manifest.Expressions;

public partial class ReplaceExpression : Expression
{
    protected ReplaceExpression(INode node, IGraph graph) : base(node, graph) { }

    public Expression Replace => this.Singular(Vocabulary.Replace, Expression.Choose);

    public Expression With => this.Singular(Vocabulary.With, Expression.Choose);

    public Expression In => this.Singular(Vocabulary.In, Expression.Choose);

    public static ReplaceExpression Wrap(INode node, IGraph graph) => new(node, graph);

    public static ReplaceExpression? Wrap(GraphWrapperNode node) => node switch { null => default, _ => Wrap(node, node.Graph) };
}
