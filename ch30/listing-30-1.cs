// Listing 30.1: a public delegate member lets any code replace the listeners or fake a notification
var kettle = new Kettle();
kettle.Boiled += temperature => Console.WriteLine($"  display: water at {temperature} °C");
kettle.Boiled += temperature => Console.WriteLine($"  phone:   your tea is ready ({temperature} °C)");

Console.WriteLine("the kettle boils:");
kettle.Heat();

kettle.Boiled = temperature => Console.WriteLine($"  logger:  {temperature}");   // = replaces the whole list
Console.WriteLine("after another component used = instead of +=:");
kettle.Heat();

Console.WriteLine("a component that should only listen calls the delegate itself:");
kettle.Boiled(20);                                                                  // nothing boiled

sealed class Kettle
{
    public Action<int>? Boiled;                    // a public field of a delegate type

    public void Heat()
    {
        // ... the water heats up ...
        Boiled?.Invoke(100);
    }
}
