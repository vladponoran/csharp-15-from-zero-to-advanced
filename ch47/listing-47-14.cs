#!/usr/bin/env dotnet
#:property PublishAot=false
// Listing 47.14: an exception inside a call
using System.Reflection;

MethodInfo pay = typeof(Desk).GetMethod("Pay")!;
try
{
    pay.Invoke(new Desk(), [-5]);
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("never reached");
}
catch (TargetInvocationException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
    Console.WriteLine($"  inside: {e.InnerException!.GetType().Name}, thrown by {e.InnerException.TargetSite}");
}

try
{
    pay.Invoke(new Desk(), BindingFlags.DoNotWrapExceptions, binder: null, [-5], culture: null);
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"without the wrapping: {e.GetType().Name}, parameter {e.ParamName}");
}

// A method that returns a Task: Invoke returns the task, and the exception waits in it
var task = (Task)typeof(Desk).GetMethod("PayAsync")!.Invoke(new Desk(), [-5])!;
try
{
    await task;
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"awaited: {e.GetType().Name}, parameter {e.ParamName}");
}

class Desk
{
    public void Pay(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }
    }

    public async Task PayAsync(int amount)
    {
        await Task.Yield();
        Pay(amount);
    }
}
