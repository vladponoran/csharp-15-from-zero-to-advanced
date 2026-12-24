// Listing 48.1: directives, and lines that only look like directives
#define SHOW_PRICES                                     // a comment may stand behind a directive
    #if SHOW_PRICES
        Console.WriteLine("1. indented directives are fine");
    #endif
#  if SHOW_PRICES
Console.WriteLine("2. spaces after the # are fine, too");
#  endif

string letter = """
    #if SHOW_PRICES
    Dune costs 9.50
    #endif
    """;
Console.WriteLine($"3. in a string, they are text:\n{letter}");

/*
#error this line is part of a comment
*/

#region The end   // these words belong to the name of the region
Console.WriteLine("4. a region changes nothing");
#endregion
