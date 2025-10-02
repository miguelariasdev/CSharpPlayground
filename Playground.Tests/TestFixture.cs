using Microsoft.Extensions.DependencyInjection;
using Playground.Lib;

namespace Playground.Tests;

public class TestFixture : IDisposable
{
    public ServiceProvider Provider { get; }

    public TestFixture()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddPlaygroundLib();

        Provider = services.BuildServiceProvider();
    }

    public void Dispose()
    {
        Provider.Dispose();
    }
}
