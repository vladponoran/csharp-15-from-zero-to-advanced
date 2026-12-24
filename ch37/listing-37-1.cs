// Listing 37.1: the same breakfast, prepared in three ways
using System.Diagnostics;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var watch = Stopwatch.StartNew();
Console.WriteLine($"synchronous:       {MakeCoffee()}, {FryEggs()}, {ToastBread()}");
Report();

string coffee = await MakeCoffeeAsync();                       // one after another: the thread is free, the clock is not
string eggs = await FryEggsAsync();
string toast = await ToastBreadAsync();
Console.WriteLine($"awaited in turn:   {coffee}, {eggs}, {toast}");
Report();

Task<string> coffeeTask = MakeCoffeeAsync();                   // all three are started...
Task<string> eggsTask = FryEggsAsync();
Task<string> toastTask = ToastBreadAsync();
Console.WriteLine($"started together:  {await coffeeTask}, {await eggsTask}, {await toastTask}");     // ...and then awaited
Report();

void Report()
{
    Console.WriteLine($"                   about {watch.ElapsedMilliseconds / 100 * 100} ms");
    watch.Restart();
}

static string MakeCoffee() { Thread.Sleep(300); return "coffee"; }
static string FryEggs() { Thread.Sleep(500); return "eggs"; }
static string ToastBread() { Thread.Sleep(200); return "toast"; }

static async Task<string> MakeCoffeeAsync() { await Task.Delay(300); return "coffee"; }
static async Task<string> FryEggsAsync() { await Task.Delay(500); return "eggs"; }
static async Task<string> ToastBreadAsync() { await Task.Delay(200); return "toast"; }
