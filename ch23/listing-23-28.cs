// Listing 23.28: an extension indexer on a struct
Rgb color = new Rgb { R = 200, G = 100, B = 50 };

color[1] = 255;                                  // by-value receiver: a copy changes
Console.WriteLine($"after color[1] = 255:    {color}");

color[1, true] = 255;                            // by-ref receiver: the variable changes
Console.WriteLine($"after color[1, true] = 255: {color}");

struct Rgb
{
    public byte R, G, B;
    public override string ToString() => $"({R}, {G}, {B})";
}

static class RgbExtensions
{
    extension(Rgb color)
    {
        public byte this[int channel]
        {
            get => channel switch { 0 => color.R, 1 => color.G, _ => color.B };
            set
            {
                if (channel == 0) color.R = value;
                else if (channel == 1) color.G = value;
                else color.B = value;
            }
        }
    }

    extension(ref Rgb color)
    {
        // A second parameter only to tell the two indexers apart in this listing
        public byte this[int channel, bool inPlace]
        {
            get => channel switch { 0 => color.R, 1 => color.G, _ => color.B };
            set
            {
                if (channel == 0) color.R = value;
                else if (channel == 1) color.G = value;
                else color.B = value;
            }
        }
    }
}
