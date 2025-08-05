namespace webapp_testing;

public class ApiFixture : IDisposable
{
    public HttpClient Client { get; }

    public ApiFixture()
    {
        Client = new()
        {
            BaseAddress = new Uri("http://localhost:5038")
        };
    }
    public void Dispose()
    {
        Client.Dispose();
    }
}
