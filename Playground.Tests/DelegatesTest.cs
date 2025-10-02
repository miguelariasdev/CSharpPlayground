using Microsoft.Extensions.DependencyInjection;
using Playground.Lib;

namespace Playground.Tests;

public class DelegatesTest : IClassFixture<TestFixture>
{
    private readonly Delegates _delegates;

    public DelegatesTest(TestFixture fixture)
    {
        _delegates = fixture.Provider.GetRequiredService<Delegates>();
    }

    [Fact]
    public void Test1()
    {
        // Arrange
        using var sw = new StringWriter();
        var originalOut = Console.Out;
        Console.SetOut(sw);

        try
        {
        // Act
            _delegates.DelegateExample();

        // Assert
            var output = sw.ToString().Trim();
            Assert.Equal("Text to print", output);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }
}
