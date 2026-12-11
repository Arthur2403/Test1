using HelloWorldCore;
using Xunit;

namespace HelloWorldCore.Tests;

public sealed class GreeterTests
{
    [Fact]
    public void Greet_WithoutName_ReturnsHelloWorld()
    {
        var greeter = new Greeter();

        var result = greeter.Greet();

        Assert.Equal("Hello World!", result);
    }

    [Theory]
    [InlineData("Alice", "Hello, Alice!")]
    [InlineData("  Bob  ", "Hello, Bob!")]
    [InlineData("", "Hello World!")]
    [InlineData("   ", "Hello World!")]
    public void Greet_WithInput_ReturnsExpectedGreeting(string input, string expected)
    {
        var greeter = new Greeter();

        var result = greeter.Greet(input);

        Assert.Equal(expected, result);
    }
}