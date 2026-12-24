// Listing 26.17: set operations
HashSet<string> ana = ["Dune", "Emma", "Walden", "Ulysses"];
HashSet<string> ion = ["Emma", "Beloved", "Dune"];

var all = new HashSet<string>(ana);                // a copy: the operations change the set itself
all.UnionWith(ion);
var both = new HashSet<string>(ana);
both.IntersectWith(ion);
var onlyAna = new HashSet<string>(ana);
onlyAna.ExceptWith(ion);
var onlyOne = new HashSet<string>(ana);
onlyOne.SymmetricExceptWith(ion);

Show("union", all);
Show("intersection", both);
Show("only Ana", onlyAna);
Show("only one", onlyOne);
Show("ana unchanged", ana);

string[] classics = ["Emma", "Dune", "Emma"];        // an array with a duplicate works too
Console.WriteLine($"classics subset of ana:   {ana.IsSupersetOf(classics)}");
Console.WriteLine($"ana subset of union:      {ana.IsSubsetOf(all)}");
Console.WriteLine($"ana proper subset:        {ana.IsProperSubsetOf(all)}, of itself: {ana.IsProperSubsetOf(ana)}");
Console.WriteLine($"ana overlaps ion:         {ana.Overlaps(ion)}");
Console.WriteLine($"both SetEquals classics:  {both.SetEquals(classics)}");
Console.WriteLine($"both == new set:          {both == new HashSet<string>(classics)}");

static void Show(string label, HashSet<string> set) =>
    Console.WriteLine($"{label + ":",-25} {string.Join(", ", set)}");
