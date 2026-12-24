using System.Runtime.InteropServices;
using Prints;

Console.WriteLine($"running on {RuntimeInformation.FrameworkDescription}, library built for {Fingerprint.BuiltFor}");
foreach (string entry in new[] { "Dune;Herbert;1965", "Dune;Herbert;1966", "Emma;Austen;1815" })
{
    Console.WriteLine(Fingerprint.Of(entry));
}
try
{
    Fingerprint.Of(null!);
}
catch (ArgumentNullException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.ParamName}");
}
