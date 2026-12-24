#!/usr/bin/env dotnet
// Listing 48.34: [Conditional] looks at the file that contains the call
#:include audit/*.cs

int texts = 0;
Trail.Write(Describe("Dune"));
Console.WriteLine($"Dune is lent; texts prepared: {texts}");
Returns.Take("Dune");

string Describe(string title)
{
    texts++;
    return $"lent: {title}";
}
