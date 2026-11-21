namespace Test;

internal class MyWebApplication : WebApplicationFactory<Program>
{
    private readonly Lazy<HttpClient> client;

    public MyWebApplication()
    {
        client = new(CreateClient, LazyThreadSafetyMode.ExecutionAndPublication);
    }

    internal HttpClient Client => client.Value;
}
