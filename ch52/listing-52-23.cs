// Listing 52.23: a traffic light that knows only three colors
foreach (Light light in Light.All)
{
    Console.WriteLine($"{light.Name,-5} -> {Next(light).Name,-5} {Rule(light)}");
}
Console.WriteLine($"same object: {ReferenceEquals(Next(Light.Red), Light.Green)}");

static Light Next(Light light) => light switch
{
    Light.RedLight => Light.Green,
    Light.GreenLight => Light.Amber,
    Light.AmberLight => Light.Red,
};
static string Rule(Light light) => light is Light.GreenLight ? "go" : "stop";

public closed class Light
{
    public static Light Red { get; } = new RedLight();
    public static Light Amber { get; } = new AmberLight();
    public static Light Green { get; } = new GreenLight();
    public static IReadOnlyList<Light> All => [Red, Amber, Green];

    public string Name { get; }
    private Light(string name) => Name = name;                  // only the classes below can call it

    public sealed class RedLight : Light { internal RedLight() : base("red") { } }
    public sealed class AmberLight : Light { internal AmberLight() : base("amber") { } }
    public sealed class GreenLight : Light { internal GreenLight() : base("green") { } }
}
