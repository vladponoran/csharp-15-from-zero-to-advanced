// Listing 31.19: anonymous types that the compiler refuses (build only)
string title = "Dune";
int year = 1965;

var a = new { Title = title, year + 1 };                  // CS0746: no name can be inferred from year + 1
var b = new { Title = title, Note = null };               // CS0828: null has no type
var c = new { Title = title, Print = Console.WriteLine }; // CS0828: a method group has no type
var d = new { Title = title };
d.Title = "Emma";                                         // CS0200: the properties are read-only
var e = [new { Title = title }];                          // CS9176: a collection expression needs a target type
