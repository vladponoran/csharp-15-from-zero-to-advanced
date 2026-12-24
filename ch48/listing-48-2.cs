// Listing 48.2: directives in the wrong place, or with too much on the line
int copies = 3; #if DEBUG
Console.WriteLine(copies);
#endif

/* prices */ #region Prices
#endregion

#if DEBUG /* only while testing */
Console.WriteLine("testing");
#endif

#ifdef DEBUG
#endif

Console.WriteLine($"{copies
#if DEBUG
    + 1
#endif
}");
