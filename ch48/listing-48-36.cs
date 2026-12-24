// Listing 48.36: four ways to leave something out
using System.Diagnostics;

const bool Detailed = false;
if (args is ["--detailed"])
{
    AppContext.SetSwitch("Desk.Detailed", true);
}
bool detailed = AppContext.TryGetSwitch("Desk.Detailed", out bool value) && value;
int prepared = 0;

#if DETAILED
Console.WriteLine(Prepare("directive"));                // 1. not compiled: could contain any mistake
#endif

if (Detailed)
{
    Console.WriteLine(Prepare("constant"));             // 2. checked by the compiler, then left out
}

WriteDetails(Prepare("attribute"));                     // 3. checked, then the call is left out

if (detailed)
{
    Console.WriteLine(Prepare("switch"));               // 4. in the program, and decided while it is running
}

Console.WriteLine($"texts prepared: {prepared}");

string Prepare(string text)
{
    prepared++;
    return $"details from the {text}";
}

[Conditional("DETAILED")]
static void WriteDetails(string text) => Console.WriteLine(text);
