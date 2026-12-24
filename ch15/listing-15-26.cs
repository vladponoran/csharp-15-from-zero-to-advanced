#!/usr/bin/env dotnet
// Listing 15.26: a file-based app in two files, before dotnet project convert
#:include listing-15-26-shelf.cs
#:property Nullable=enable

Shelf shelf = new Shelf("Fiction");
shelf.Add("Dune");
shelf.Add("Emma");
Console.WriteLine(shelf.Describe());
