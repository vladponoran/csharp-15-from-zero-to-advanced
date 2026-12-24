// Exercise 37.1: predict the order
Console.WriteLine("1 main");
Task<string> a = FirstAsync();
Task<string> b = SecondAsync();
Console.WriteLine("5 main: both started");
Console.WriteLine(await a);
Console.WriteLine(await b);

static async Task<string> FirstAsync()
{
    Console.WriteLine("2 first: start");
    await Task.Delay(200);
    Console.WriteLine("7 first: end");
    return "8 first: result";
}

static async Task<string> SecondAsync()
{
    Console.WriteLine("3 second: start");
    await Task.CompletedTask;
    Console.WriteLine("4 second: still on the same thread");
    await Task.Delay(100);
    Console.WriteLine("6 second: end");
    return "9 second: result";
}
