// Listing 14.14: the field keyword: logic in one accessor, no backing field to declare
Profile profile = new Profile();
profile.UserName = "  Ana.Pop  ";
Console.WriteLine($"[{profile.UserName}]");

profile.Age = 34;
profile.Age = 34;                                   // same value: not counted as a change
profile.Age = 35;
Console.WriteLine($"age {profile.Age}, changes {profile.AgeChanges}");

try
{
    profile.Age = -1;
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"refused: {e.ParamName} = {e.ActualValue}");
}

Console.WriteLine(profile.Signature);                // computed on the first read...
Console.WriteLine(profile.Signature);                // ...and reused afterwards

class Profile
{
    public string UserName
    {
        get;
        set => field = value.Trim().ToLowerInvariant();   // only the set accessor has logic
    } = "";

    public int Age
    {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            if (value != field)
            {
                field = value;
                AgeChanges++;
            }
        }
    }

    public int AgeChanges { get; private set; }

    public string Signature                         // a lazily computed, cached value
    {
        get
        {
            if (field is null)
            {
                Console.WriteLine("  (computing the signature)");
                field = $"{UserName}, {Age}";
            }
            return field;
        }
    }
}
