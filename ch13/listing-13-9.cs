// Listing 13.9: construction pitfalls, and a private constructor
Registry registry = new Registry();
Sensor kitchen = new Sensor("kitchen", 30, registry);
Console.WriteLine($"after the constructor: {kitchen.Describe()}");

try
{
    Config config = new Config();
}
catch (FormatException e)
{
    Console.WriteLine($"new Config() failed in a field initializer: {e.Message}");
}

Coupon first = new Coupon("SUMMER");
Coupon second = first.Renew();                      // Renew uses the private constructor
Console.WriteLine($"{first.Describe()} -> {second.Describe()}");

class Registry
{
    public void Add(Sensor sensor)
    {
        // Called while the sensor's constructor is still running
        Console.WriteLine($"registered too early: {sensor.Describe()}");
    }
}

class Sensor
{
    private readonly string name;
    private readonly int limit;

    public Sensor(string name, int limit, Registry registry)
    {
        registry.Add(this);                         // this escapes before the fields are assigned
        this.name = name;
        this.limit = limit;
    }

    public string Describe() => $"name = {name ?? "null"}, limit = {limit}";
}

class Config
{
    private readonly int port = int.Parse("80a");   // throws before any constructor body runs

    public Config()
    {
        Console.WriteLine($"constructor body, port {port}");   // never printed
    }
}

class Coupon
{
    private readonly string code;
    private readonly int generation;

    public Coupon(string code) : this(code, 1)      // public: validates what outside code passes
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
    }

    private Coupon(string code, int generation)     // private: only the class itself can call it
    {
        this.code = code;
        this.generation = generation;
    }

    public Coupon Renew() => new Coupon(code, generation + 1);

    public string Describe() => $"{code}#{generation}";
}
