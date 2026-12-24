// Listing 17.23: Modifiers that cannot be combined with closed (build only)
closed class Shape { }                        // allowed: implicitly abstract
closed sealed class Token { }                 // CS9381: closed and sealed contradict each other
closed static class Units { }                 // CS9381: and so do closed and static
closed abstract class Node { }                // CS9384: closed already implies abstract
