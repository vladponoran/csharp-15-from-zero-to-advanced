// Listing 19.26: a [Flags] enum: combining, testing, adding and removing options
Permissions user = Permissions.Read | Permissions.Write;
Console.WriteLine($"user: {user} ({(int)user}, binary {(int)user:B4})");

Console.WriteLine($"can read:    {(user & Permissions.Read) != 0}");
Console.WriteLine($"can delete:  {(user & Permissions.Delete) != 0}");
Console.WriteLine($"HasFlag(Write): {user.HasFlag(Permissions.Write)}");

Permissions needed = Permissions.Read | Permissions.Delete;
Console.WriteLine($"all of {needed}: {(user & needed) == needed}, HasFlag: {user.HasFlag(needed)}");
Console.WriteLine($"any of {needed}: {(user & needed) != 0}");

user |= Permissions.Delete;                   // add
Console.WriteLine($"after |= Delete:  {user}");
user &= ~Permissions.Write;                   // remove
Console.WriteLine($"after &= ~Write:  {user}");
user ^= Permissions.Share;                    // toggle on
Console.WriteLine($"after ^= Share:   {user}");
user ^= Permissions.Share;                    // toggle off
Console.WriteLine($"after ^= Share:   {user}");

Permissions everything = Permissions.Read | Permissions.Write | Permissions.Delete | Permissions.Share;
Console.WriteLine($"all four: {everything}");
Console.WriteLine($"None: {Permissions.None}, HasFlag(None): {user.HasFlag(Permissions.None)}");

[Flags]
enum Permissions
{
    None = 0,
    Read = 1,                                 // 0001
    Write = 1 << 1,                           // 0010
    Delete = 1 << 2,                          // 0100
    Share = 1 << 3,                           // 1000
    Edit = Read | Write,                      // a named combination
    All = Read | Write | Delete | Share
}
