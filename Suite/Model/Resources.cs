using System.Reflection;
using VDS.RDF.JsonLd;
using VDS.RDF.Parsing;

namespace Model;

public class Resources
{
    public static readonly Uri Base = new("http://lws.example.com/");

    public static readonly Uri LwsContext = new("https://www.w3.org/ns/lws/v1");

    public static Manifest.Graph Graph => Parse(new(Base, "new.ttl"));

    private static Type ThisClass => typeof(Resources);

    private static Assembly ThisAssembly => ThisClass.Assembly;

    private static string ThisType => ThisClass.FullName!;

    public static Stream Stream(string name) =>
        ThisAssembly.GetManifestResourceStream($"{ThisType}.{name.Replace("/", ".").Replace("-", "_")}")
        ?? throw new Exception($"Resource not found:  [{ThisType}.{name}]"); // TODO: Specific exception

    public static TextReader Reader(string name) => new StreamReader(Stream(name));

    public static string String(string name) => Reader(name).ReadToEnd();

    public static JsonLdParser JsonLdParser(Uri baseUri) =>
        new(new()
        {
            Base = baseUri,
            DocumentLoader = Loader
        });

    public static RemoteDocument Loader(Uri uri, JsonLdLoaderOptions _)
    {
        if (uri == LwsContext)
        {
            return new RemoteDocument { Document = String("lws_v1.jsonld") };
        }

        if (!Base.IsBaseOf(uri))
        {
            throw new Exception("Unknown context document URI");
        }

        return new RemoteDocument { Document = String(Base.MakeRelativeUri(uri).ToString()) };
    }

    public static Manifest.Graph Parse(Uri uri)
    {
        var g = new Graph { BaseUri = uri };
        new TurtleParser().Load(g, Reader(Base.MakeRelativeUri(uri).ToString()));

        var templates = new Graph();
        new TurtleParser().Load(templates, Reader("templates.ttl"));
        g.Merge(templates);

        TemplateExpander.Expand(g);

        return new Manifest.Graph(g);
    }
}
