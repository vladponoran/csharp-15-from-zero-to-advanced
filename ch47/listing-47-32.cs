#!/usr/bin/env dotnet
#:property AllowUnsafeBlocks=true
#:property EmitCompilerGeneratedFiles=true
#:property CompilerGeneratedFilesOutputPath=generated-47-32
// Listing 47.32: a function of Windows, with generated code
using System.Runtime.InteropServices;

if (OperatingSystem.IsWindows())
{
    Console.WriteLine($"compared like the Explorer: {Native.CompareLogical("volume 9", "volume 10")}, ordinal: {Math.Sign(string.CompareOrdinal("volume 9", "volume 10"))}");
    bool exists = Native.FileExists("there is no such file.txt");
    Console.WriteLine($"exists: {exists}, error {Marshal.GetLastPInvokeError()}: {Marshal.GetLastPInvokeErrorMessage()}");
}

// The compiler has also written the generated file next to this one
string file = Directory.GetFiles("generated-47-32", "LibraryImports.g.cs", SearchOption.AllDirectories).Single();
Console.WriteLine($"{Path.GetFileName(file)}: {File.ReadLines(file).Count()} lines");

static partial class Native
{
    [LibraryImport("shlwapi", EntryPoint = "StrCmpLogicalW", StringMarshalling = StringMarshalling.Utf16)]
    public static partial int CompareLogical(string left, string right);

    [LibraryImport("shlwapi", EntryPoint = "PathFileExistsW", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool FileExists(string path);
}
