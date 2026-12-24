// Listing 14.13: properties and nullable reference types: attributes and flow analysis
using System.Diagnostics.CodeAnalysis;

User user = new User();
user.Name = null;                                   // [AllowNull]: the setter accepts null
Console.WriteLine($"name: '{user.Name}', length {user.Name.Length}");   // the getter never returns null

user.Nickname = null;                               // CS8625: [DisallowNull] on a string? property
Console.WriteLine($"nickname: {user.Nickname ?? "(none)"}");

try
{
    Console.WriteLine(user.LastSearch.Length);      // CS8602: [MaybeNull] on a string property
}
catch (NullReferenceException)
{
    Console.WriteLine("LastSearch was null, as [MaybeNull] warned");
}

Document document = new Document();
if (document.Title is not null)
{
    document.Clear();                               // sets Title to null: the analysis does not see it
    try
    {
        Console.WriteLine(document.Title.Length);   // no warning, yet Title is null here
    }
    catch (NullReferenceException)
    {
        Console.WriteLine("Title became null inside Clear(), without a warning");
    }
}
document.Reset();                                   // [MemberNotNull]: Title is known to be set
Console.WriteLine($"after Reset: '{document.Title}', length {document.Title.Length}");

class User
{
    private string name = "";
    private string? nickname;

    [AllowNull]                                     // may be set to null...
    public string Name
    {
        get => name;                                // ...but is never read as null
        set => name = value ?? "";
    }

    [DisallowNull]                                  // may be read as null, but never set to null
    public string? Nickname
    {
        get => nickname;
        set => nickname = value;
    }

    [MaybeNull]                                     // may be read as null, despite its type
    public string LastSearch { get; set; } = null!;
}

class Document
{
    public string? Title { get; set; } = "Draft";

    public void Clear() => Title = null;

    [MemberNotNull(nameof(Title))]
    public void Reset() => Title = "Untitled";
}
