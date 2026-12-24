namespace Library;

// How this program was built. Everything here is decided by the compiler, except the version of .NET on which it runs.
public static class BuildInfo
{
#if DEBUG
    public const string Configuration = "Debug";
#elif RELEASE
    public const string Configuration = "Release";
#else
#error Build the library as Debug or Release.
#endif

#if NET11_0_OR_GREATER
    public const int BuiltFor = 11;
#else
    public const int BuiltFor = 10;
#endif

    public static string Text => $"{Configuration} build for .NET {BuiltFor}, running on .NET {Environment.Version.Major}";
}
