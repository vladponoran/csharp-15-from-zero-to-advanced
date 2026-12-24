// Listing 36.4: a foreground thread keeps the process alive, a background thread does not
var foreground = new Thread(() => Work("foreground", 3));
var background = new Thread(() => Work("background", 100)) { IsBackground = true };
foreground.Start();
background.Start();
Console.WriteLine("the last statement of the program");

static void Work(string name, int steps)
{
    try
    {
        for (int step = 1; step <= steps; step++)
        {
            Thread.Sleep(100);
            Console.WriteLine($"  {name}: step {step} of {steps}");
        }
        Console.WriteLine($"  {name}: finished");
    }
    finally
    {
        Console.WriteLine($"  {name}: finally");
    }
}
