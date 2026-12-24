#!/usr/bin/env dotnet
#:include listing-13-27-shapes.cs
// Listing 13.27: file-local types: the same name in two files, without a conflict
Rectangle room = new Rectangle(4, 3);
Console.WriteLine(room.Describe());                 // uses Helper from the other file
Console.WriteLine(new Helper().Banner("report"));   // this file's own Helper

file class Helper                                   // visible only in this file
{
    public string Banner(string text) => $"*** {text.ToUpperInvariant()} ***";
}
