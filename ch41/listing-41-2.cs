// Listing 41.2: putting paths together, and keeping them inside a folder
Console.WriteLine(Path.Combine("books", "2027", "dune.txt"));
Console.WriteLine(Path.Combine("books/", "dune.txt"));             // no second separator
Console.WriteLine(Path.Combine("books", "/secret.txt"));           // the second path begins at the root, and wins
Console.WriteLine(Path.Join("books", "/secret.txt"));              // Join only joins

string root = Path.GetFullPath("uploads");                         // relative to the current directory
Console.WriteLine(root);
Console.WriteLine(Path.GetFullPath("uploads/2027/./../dune.txt"));
Console.WriteLine(Path.GetRelativePath(root, Path.GetFullPath("books/dune.txt")));

foreach (string name in new[] { "dune.txt", "2027/dune.txt", "../books/dune.txt", "/secret.txt", "../uploads-old/dune.txt", "." })
{
    string full = Path.GetFullPath(Path.Combine(root, name));
    Console.WriteLine($"{name,-24} careless: {full.StartsWith(root),-6} careful: {IsInside(root, full)}");
}

// True if the full path lies below the folder. Compares whole parts of the path, not characters.
static bool IsInside(string folder, string full)
{
    string relative = Path.GetRelativePath(folder, full);
    return relative is not ("." or "..") && !relative.StartsWith(".." + Path.DirectorySeparatorChar) && !Path.IsPathRooted(relative);
}
