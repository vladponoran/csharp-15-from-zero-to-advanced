using System.Runtime.InteropServices;
using Texts;

var title = new Title("The Grapes  of Wrath", 1939);
Console.WriteLine(RuntimeInformation.FrameworkDescription);
Console.WriteLine($"{title.Mentions("wrath")}, {title.Mentions("anger")}");
Console.WriteLine(string.Join("|", title.Words()));
Console.WriteLine($"[{title.Shorten(10)}] [{title.Shorten(100)}] [{title.Shorten(0)}]");
try
{
    title.Shorten(-1);
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.ParamName}");
}
