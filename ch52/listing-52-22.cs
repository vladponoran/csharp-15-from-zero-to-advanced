// Listing 52.22: which parts of .NET itself are not finished?
#:property PublishAot=false
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

const BindingFlags Declared = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
var byNumber = new SortedDictionary<string, SortedSet<string>>();
int members = 0, needPreview = 0;

foreach (string file in Directory.GetFiles(RuntimeEnvironment.GetRuntimeDirectory(), "System*.dll"))
{
    if (Path.GetFileName(file).Contains(".Native."))
    {
        continue;                                               // written in C and C++
    }
    foreach (Type type in Assembly.Load(Path.GetFileNameWithoutExtension(file)).GetTypes().Where(t => t.IsVisible))
    {
        foreach (MemberInfo member in (MemberInfo[])[type, .. type.GetMembers(Declared).Where(m => m is not Type)])
        {
            members++;
            needPreview += member.IsDefined(typeof(RequiresPreviewFeaturesAttribute)) ? 1 : 0;
            if (member.GetCustomAttribute<ExperimentalAttribute>() is { DiagnosticId: var number })
            {
                byNumber.TryAdd(number, []);
                byNumber[number].Add(member is Type ? type.Name : $"{type.Name}.{member.Name}");
            }
        }
    }
}

Console.WriteLine($"{RuntimeInformation.FrameworkDescription}: more than {members / 1000 * 1000} types and members");
Console.WriteLine($"[RequiresPreviewFeatures]: {needPreview}");
foreach ((string number, SortedSet<string> names) in byNumber)
{
    Console.WriteLine($"[Experimental(\"{number}\")]: {names.Count,2}, for example {names.Min}");
}
