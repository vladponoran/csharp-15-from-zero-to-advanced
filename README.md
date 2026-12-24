# C# 15: From Zero to Advanced – the code

This repository contains the code of the book *C# 15: From Zero to Advanced* by Vlad Ponoran: all the listings, the projects and the solutions to the exercises. The files are the same as in the book.

## What you need

- The **.NET 11 SDK**, from <https://dotnet.microsoft.com/download>. The code was run with version 11.0.101 on Windows 11. Check your version with `dotnet --version`.
- Any text editor. Chapter 2 shows how to set up VS Code.
- An internet connection for the listings that use NuGet packages. The SDK downloads the packages the first time you run such a listing.

## Getting the code

Choose **Code > Download ZIP** on the GitHub page and unpack the file, or clone the repository with Git.

## Where to find a listing

The caption of every listing in the book contains the path of its file, for example `code/ch01/listing-1-1.cs`. The folder `code` of the book is the top folder of this repository, so this file is `ch01/listing-1-1.cs` here.

| Folder | Contents |
|---|---|
| `ch01` … `ch54` | the listings and projects of each chapter |
| `appendix-a` | the listings of Appendix A |
| `appendix-d` | the solutions to the exercises, one folder per chapter |

## Running a listing

Almost every listing is a complete program in a single file. Open a terminal in the folder of the chapter and give `dotnet run` the name of the file:

```text
cd ch01
dotnet run listing-1-1.cs
```

The first run takes a few seconds, because the SDK compiles the file. Section 1.5 and Chapter 2 of the book explain this in more detail.

If the terminal is in a folder that also contains a `.csproj` file, use `dotnet run --file <name>.cs`. Otherwise `dotnet run` starts the project.

## Running a project

A folder with a `.csproj` file is a project. Go to that folder and type `dotnet run`, or name the folder:

```text
cd ch03
dotnet run --project Anatomy
```

In Chapter 2, you create the projects yourself with `dotnet new`. Therefore `ch02/HelloApp`, `ch02/Calc` and `appendix-d/ch02/challenge-2` contain only the source files that you put into them, without the project files.

Some projects are built for more than one version of .NET. For these, `dotnet run` asks for a framework, for example `-f net11.0`.

The two large applications are solutions with several projects:

```text
cd ch51/Library
dotnet run --project src/Library.App -f net11.0 -- --Library:Practice=true
```

```text
cd ch54/Lectern
dotnet run --project src/Lectern.App
```

Type `help` to see the commands of the application. To run the tests of Lectern, type `dotnet test` in `ch54/Lectern`.

## Code that does not compile, on purpose

Some listings show what the compiler refuses or warns about. In the book, they are followed by a block labeled **Compiler output**. In many of them, comments such as `// CS0266` mark the lines with the expected error or warning. Examples are `ch11/listing-11-5.cs` and `ch12/listing-12-7.cs`. A few projects do not compile either, for example `ch50/Circle`, where two projects need each other.

The same is true for the small files in `ch52/future`: they show ideas for later versions of C#, which the compiler does not accept yet.

If such a file does not compile, nothing is wrong with your installation.

## Good to know

- **Output that varies.** Some programs print times, dates, random numbers or facts about your computer. The book says so next to their output.
- **Windows only.** A few projects have a target for .NET Framework 4.8 (`net48`) or for Windows. These targets run only on Windows; `ch52/Harbor/OldDesk` has no other target.
- **Your own packages.** `ch50/Consumer` uses packages that you create first: in the folder `ch50`, type `dotnet pack Parcels/Parcels.slnx -o packages`.
- **Online service.** A few programs, such as `ch45/listing-45-21.cs`, ask the public service Open Library. They need an internet connection, and their answers can change.
- **Solutions of Chapters 53 and 54.** The folders `exercise-…` in `appendix-d/ch53` and `appendix-d/ch54` contain only the files that are different from the project of the chapter. Copy them over a copy of `ch53/Lectern` or `ch54/Lectern`.

## License

The code in this repository is available under the [MIT License](LICENSE): you may use it in your own programs. The license does not cover the text of the book.
