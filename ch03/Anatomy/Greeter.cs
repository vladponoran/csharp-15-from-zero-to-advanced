// Listing 3.11: Greeter.cs, a documented class in its own namespace
namespace Anatomy.Greetings;

/// <summary>
/// Builds greetings in a fixed style.
/// </summary>
public class Greeter
{
    /// <summary>
    /// Creates a greeting for the given person.
    /// </summary>
    /// <param name="name">The name of the person to greet.</param>
    /// <returns>A greeting such as <c>Hello, Ana!</c>.</returns>
    public string Greet(string name)
    {
        StringBuilder text = new();
        text.Append("Hello, ").Append(name).Append('!');
        return text.ToString();
    }

    public string Shout(string name) => Greet(name).ToUpperInvariant();
}
