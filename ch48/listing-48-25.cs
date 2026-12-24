// Listing 48.25: mistakes in a #pragma are only warnings, or nothing at all
#pragma warning disable cs0219                          // lower case: another name, and no message
int a = 1;
#pragma warning disable CS02190                         // no such warning, and no message
int b = 2;
#pragma warning disable CS0219 CS0168                   // the comma is missing
int c = 3;
#pragma warning off CS0219
int d = 4;
#pragma warnings disable CS0219
int e = 5;
#pragma warning disable 219, CA1822, nullable           // numbers, names of other tools, and one group
int f = 6;
Console.WriteLine("built");
