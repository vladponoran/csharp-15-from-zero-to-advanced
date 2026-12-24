// What a seat offers: any combination of these options
[Flags]
enum Facilities : byte
{
    None = 0,
    Power = 1 << 0,
    Window = 1 << 1,
    Quiet = 1 << 2,
    Lamp = 1 << 3,
    Accessible = 1 << 4,
    All = Power | Window | Quiet | Lamp | Accessible
}

// Where a seat is: exactly one of these values
enum Zone
{
    Main = 1,
    Gallery,
    Basement
}
