// Listing 14.17: the warnings of the field keyword
Console.WriteLine(new Legacy().Total);

class Legacy
{
    private int field = 10;                         // a member that happens to be called "field"

    public int Total => field * 2;                  // CS9258: field is now the keyword

    public int Safe => this.field * 2;              // this.field: the member, no warning

    public int Count
    {
        get { return 0; }                           // CS9266: does not use field...
        set => field = value;                       // ...although the other accessor does
    }
}
