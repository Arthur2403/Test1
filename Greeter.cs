namespace HelloWorldCore;

public sealed class Greeter
{
    public string Greet(string? name = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return "Hello World!";
        }

        return $"Hello, {name.Trim()}!";
    }
}