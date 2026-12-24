// Listing 20.22: tuple mistakes that the compiler reports (this file does not compile)
(int A, int B) named = (X: 1, Y: 2);              // warning: the names X and Y are lost
var single = (1);                                  // just an int in parentheses
Console.WriteLine(single.Item1);
(int, int) wrong = (1, 2, 3);                      // the arity must match
(int, string) bad = ("one", 1);                    // the elements must convert
var noType = (null, 1);                            // null has no type
(int Item2, int Item1) swapped = (1, 2);           // ItemN names in the wrong place
(int A, int A) twice = (1, 2);                     // duplicate names
Console.WriteLine($"{named.A} {swapped} {twice}");
