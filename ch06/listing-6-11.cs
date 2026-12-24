// Listing 6.11: the exact rules of raw string literals
string quotes = """"She wrote """triple""" quotes."""";
Console.WriteLine(quotes);

string startsWithQuote = """
    "Quoted," she said.
    """;
Console.WriteLine(startsWithQuote);

string indented = """
        level 0
          level 2
            level 4

        after an empty line
        """;
Console.WriteLine(indented);

string trailing = """
    Line with a line break after it

    """;
Console.WriteLine($"[{trailing}]");

int x = 3;
string css = $$$"""
    .box { width: {{{x * 10}}}px; } /* {{ stays */
    """;
Console.WriteLine(css);
