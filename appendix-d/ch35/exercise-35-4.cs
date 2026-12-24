// Exercise 35.4: a document as a closed hierarchy of blocks, with a union for the inline parts
Block[] document =
[
    new Heading(1, "Pattern matching"),
    new Paragraph(["Patterns describe ", new Emphasis("shapes"), " of values; see ", new Link("the docs", "https://learn.microsoft.com"), "."]),
    new Steps([]),
    new Steps(["read the input"]),
    new Steps(["test the type", "test the properties", "take the positions"]),
    new Image("tree.png", Alt: null),
    new Heading(2, "Exhaustiveness"),
    new Quote(new Paragraph(["A switch without a discard ", new Emphasis("is checked"), "."]), "the compiler"),
];
foreach (Block block in document)
{
    Console.WriteLine(Markdown(block));
}
Console.WriteLine($"words: {document.Sum(Words)}");

static string Markdown(Block block) => block switch
{
    Heading(var level, var text) => $"{new string('#', level)} {text}",
    Paragraph(var parts) => string.Concat(parts.Select(Inline)),
    Steps([]) => "",
    Steps([var only]) => $"Step: {only}",
    Steps(var items) => string.Join("\n", items.Select((item, i) => $"{i + 1}. {item}")),
    Image(var url, null) => $"![]({url})",
    Image(var url, var alt) => $"![{alt}]({url})",
    Quote(var inner, var source) => $"> {Markdown(inner)} ({source})",
};

static string Inline(Part part) => part switch
{
    string text => text,
    Emphasis(var text) => $"*{text}*",
    Link(var text, var url) => $"[{text}]({url})",
    null => "",
};

static int Words(Block block) => block switch
{
    Heading(_, var text) => Count(text),
    Paragraph(var parts) => parts.Sum(p => Count(p switch { string t => t, Emphasis(var t) => t, Link(var t, _) => t, null => "" })),
    Steps(var items) => items.Sum(Count),
    Image => 0,
    Quote(var inner, _) => Words(inner),
};

static int Count(string text) => text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;

closed record Block;
sealed record Heading(int Level, string Text) : Block;
sealed record Paragraph(Part[] Parts) : Block;
sealed record Steps(string[] Items) : Block;
sealed record Image(string Url, string? Alt) : Block;
sealed record Quote(Paragraph Inner, string Source) : Block;      // the case added in (b)
record Emphasis(string Text);
record Link(string Text, string Url);
union Part(string, Emphasis, Link);
