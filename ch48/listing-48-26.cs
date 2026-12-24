// Listing 48.26: the two switches behind #nullable
#nullable enable
string? a = Find();
string b = null;                                        // CS8600
Console.WriteLine(a.Length);                            // CS8602

#nullable disable
string? c = Find();                                     // CS8632: the ? has no meaning here
string d = null;
Console.WriteLine(c.Length);

#nullable enable annotations
string? e = Find();                                     // the ? counts, for others who read it
string f = null;
Console.WriteLine(e.Length);

#nullable disable annotations
#nullable enable warnings
string g = null;                                        // no promise was made, so there is none to break
Console.WriteLine(g.Length);                            // CS8602: but this is dangerous

#nullable restore                                       // as the project says: enable
string h = null;                                        // CS8600
Console.WriteLine(b + d + f + h);

static string? Find() => null;
