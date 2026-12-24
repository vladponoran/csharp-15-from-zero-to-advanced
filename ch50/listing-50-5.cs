// Listing 50.5: a public member may mention only public types (build only)
#:property OutputType=Library
public class Pigeon : Bird, IRoutable
{
    private readonly Route route = new(1);                         // private: nobody outside sees the type
    internal Route Direct => route;                                // internal: fine as well

    public Route Route => route;                                   // 1. a property
    public Route Reverse() => new(-route.Zone);                    // 2. a result
    public void Follow(Route other) { }                            // 3. a parameter
}                                                                  // 4. the base class, in the first line; the interface is allowed

internal sealed record Route(int Zone);
internal class Bird;
internal interface IRoutable;
