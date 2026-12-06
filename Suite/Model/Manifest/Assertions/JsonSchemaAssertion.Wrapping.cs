namespace Model.Manifest.Assertions;

public partial class JsonSchemaAssertion : ValueAssertion
{
    protected JsonSchemaAssertion(INode node, IGraph graph) : base(node, graph) { }

    public Expression Schema => this.Singular(Vocabulary.Schema, Expression.Choose);

    public static JsonSchemaAssertion Wrap(INode node, IGraph graph) => new(node, graph);

    public static JsonSchemaAssertion? Wrap(GraphWrapperNode node) => node switch { null => default, _ => Wrap(node, node.Graph) };
}
