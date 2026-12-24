// Listing 14.15: an initializer writes the backing field directly; assignments call the setter
Tag first = new Tag();
Tag second = new Tag { Name = "  Final  " };
Tag third = new Tag("  Review  ");
Console.WriteLine($"[{first.Name}] [{second.Name}] [{third.Name}]");
Console.WriteLine($"setter calls: {first.SetterCalls}, {second.SetterCalls}, {third.SetterCalls}");

class Tag
{
    public Tag()
    {
    }

    public Tag(string name)
    {
        Name = name;                                // an assignment: runs the set accessor
    }

    public string Name
    {
        get;
        set
        {
            SetterCalls++;
            field = value.Trim();
        }
    } = "  Draft  ";                                // an initializer: bypasses the set accessor

    public int SetterCalls { get; private set; }
}
