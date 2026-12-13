namespace Model.Manifest;

public class Graph(IGraph original) : WrapperGraph(original)
{
    public Node Manifest => this.SubjectsOf(Vocabulary.Test, Node.Wrap).Union(this.SubjectsOf(Vocabulary.Include, Node.Wrap)).Single();

    public IEnumerable<StepTemplate> StepTemplates => this.InstancesOf(Vocabulary.StepTemplate, StepTemplate.Wrap);
}
