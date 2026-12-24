#!/usr/bin/env dotnet
#:property PublishAot=false
// Listing 47.20: delegates and events
using System.Reflection;

var kettle = new Kettle();

// From a delegate to the method, and from a method to a delegate
Action<int> heat = kettle.Heat;
Console.WriteLine($"the delegate calls {heat.Method} of {heat.Method.DeclaringType}, on an object: {ReferenceEquals(heat.Target, kettle)}");
Func<int, int> twice = x => 2 * x;
Console.WriteLine($"a lambda is a method of the class {twice.Method.DeclaringType}, public: {twice.Method.IsPublic}");
var bound = typeof(Kettle).GetMethod("Heat")!.CreateDelegate<Action<int>>(kettle);
var open = typeof(Kettle).GetMethod("Heat")!.CreateDelegate<Action<Kettle, int>>();
bound(30);
open(kettle, 20);

// DynamicInvoke calls any delegate without knowing its type
Delegate unknown = twice;
Console.WriteLine($"DynamicInvoke: {unknown.DynamicInvoke(21)}, with {unknown.Method.GetParameters().Length} parameter");

// Subscribing to every event of an object, whatever its type is
foreach (EventInfo e in kettle.GetType().GetEvents())
{
    MethodInfo listener = typeof(Listener).GetMethod(nameof(Listener.Hear))!.MakeGenericMethod(e.EventHandlerType!.GenericTypeArguments);
    e.AddEventHandler(kettle, listener.CreateDelegate(e.EventHandlerType, new Listener(e.Name)));
    Console.WriteLine($"listening to {e.Name}, a {e.EventHandlerType}");
}
heat(40);
heat(20);

class Listener(string name)
{
    public void Hear<T>(object? sender, T argument) => Console.WriteLine($"  {name}: {argument}");
}

class Kettle
{
    private int degrees;
    public event EventHandler<int>? Heated;
    public event EventHandler<string>? Boiled;

    public void Heat(int by)
    {
        degrees += by;
        Heated?.Invoke(this, degrees);
        if (degrees >= 100)
        {
            Boiled?.Invoke(this, "tea, please");
        }
    }
}
