#!/usr/bin/env dotnet
#:include ../ch45/LocalServer.cs
#:include StandIn.cs
// Listing 54.15: starts the stand-in for the service, and then another program that uses it
using System.Diagnostics;

if (args is not [var program, .. var arguments])
{
    Console.Error.WriteLine("arguments: <program> [its own arguments, with ADDRESS where the address of the service belongs]");
    return 1;
}
await using LocalServer server = StandIn.Start(latency: TimeSpan.FromMilliseconds(300));
using Process process = Process.Start(new ProcessStartInfo(program, arguments.Select(text => text.Replace("ADDRESS", server.Address.ToString()))))!;
await process.WaitForExitAsync();                                              // keyboard and screen belong to the other program
return process.ExitCode;
