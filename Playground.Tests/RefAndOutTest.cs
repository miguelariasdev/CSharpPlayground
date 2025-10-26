using Microsoft.Extensions.DependencyInjection;
using Playground.Lib;

namespace Playground.Tests;

public class RefAndOutTest : IClassFixture<TestFixture>
{
    private readonly RefAndOut _refAndOut;

    public RefAndOutTest(TestFixture fixture)
    {
        _refAndOut = fixture.Provider.GetRequiredService<RefAndOut>();
    }

    [Fact]
    public void refExample_ShouldDoubleTheValue()
    {
        // Arrange
        int number = 5;

        // Act
        _refAndOut.DuplicateRefNumber(ref number);

        // Assert
        Assert.Equal(10, number);
    }

    [Fact]
    public void outExample_ShouldCalculateAreaCorrectly()
    {
        // Arrange
        int radio = 3;

        // Act
        _refAndOut.CalculateTheArea(radio, out int area);

        // Assert
        int expectedArea = (int)(Math.PI * radio * radio);
        Assert.Equal(expectedArea, area);
    }
}
