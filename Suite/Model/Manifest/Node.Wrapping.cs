namespace Model.Manifest;

public class Node : GraphWrapperNode
{
    protected Node(INode node, IGraph graph) : base(node, graph) { }

    public string ManifestName => this.Singular(Vocabulary.ManifestName, ValueMappings.As<string>);

    public ISet<TestCase> Test => this.Objects(Vocabulary.Test, TestCase.Wrap, TestCase.Wrap);

    public ISet<Uri> Include => this.Objects(Vocabulary.Include, NodeMappings.From, ValueMappings.As<Uri>);

    public static Node Wrap(INode node, IGraph graph) => new(node, graph);

    public static Node? Wrap(GraphWrapperNode node) => node switch { null => default, _ => Wrap(node, node.Graph) };
}
