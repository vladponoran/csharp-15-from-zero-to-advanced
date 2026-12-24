// Listing 48.22: messages from the author to whoever builds the program
#warning The fines of 2027 are not decided yet.

#if NET12_0_OR_GREATER
#error Remove the workaround below: .NET 12 no longer needs it.
#endif

#if !AUDIT && !NO_AUDIT
#error Define AUDIT or NO_AUDIT, so that nobody forgets to decide.
#endif

#error version

decimal fine = 0.25m;                                   // TODO: a comment is not a message
Console.WriteLine(fine);
