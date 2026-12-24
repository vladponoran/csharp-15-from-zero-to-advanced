// Listing 48.33: directives of the SDK in the wrong place
#!/usr/bin/env dotnet
#if DEBUG
#:property AssemblyTitle=Letters
#endif
using System.Text;
#:property Company=Library

Console.WriteLine(new StringBuilder("never built"));
