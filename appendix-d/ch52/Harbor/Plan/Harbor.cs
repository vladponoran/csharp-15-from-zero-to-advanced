// Exercise 52.2 (solution): the harbor can be asked
using System.Globalization;
using System.Xml.Linq;
using Tides;

public class Harbor
{
    private const int LongestWait = 4;
    private readonly List<XElement> berths;
    private readonly ITide tide;
    private readonly Dictionary<string, Mooring?[]> plan = [with(StringComparer.OrdinalIgnoreCase)];

    public Harbor(XElement map, ITide tide)
    {
        this.tide = tide;
        berths = [.. map.Elements("berth")];
        foreach (XElement berth in berths)
        {
            plan[berth["name"]] = new Mooring?[24];
        }
    }

    public Mooring? this[string berth, int hour] => plan[berth, hour];

    public Answer Moor(Arrival arrival)
    {
        (Ship ship, int hour, int hours) = arrival;
        List<XElement> longEnough = [.. berths.Where(berth => Length(berth) >= ship.Length)];
        if (longEnough is [])
        {
            return new TooLong(berths.Max(Length));
        }
        if (!longEnough.Exists(berth => Enumerable.Range(0, 24).Any(h => IsSafe(berth, ship, h))))
        {
            return new TooDeep(ship.Draft);
        }

        Mooring? found = null;
        int last = Math.Min(hour + LongestWait, 24 - hours);

        search:
        for (int start = hour; start <= last; start++)
        {
            next:
            foreach (XElement berth in longEnough)
            {
                for (int h = start; h < start + hours; h++)
                {
                    if (plan[berth["name"], h] is not null || !IsSafe(berth, ship, h))
                    {
                        continue next;              // this berth is not possible, try the next one
                    }
                }
                found = new Mooring(ship, berth["name"], start, start + hours);
                break search;                       // the first possible place is good enough
            }
        }

        if (found is null)
        {
            return new NoPlace(hour, last);
        }
        for (int h = found.From; h < found.To; h++)
        {
            plan[found.Berth, h] = found;
        }
        return found;
    }

    public int Cancel(string name)
    {
        int freed = 0;
        foreach (Mooring?[] hours in plan.Values)
        {
            for (int h = 0; h < hours.Length; h++)
            {
                if (hours[h]?.Ship.Name == name)
                {
                    hours[h] = null;
                    freed++;
                }
            }
        }
        return freed;
    }

    public string Line(string berth) =>
        string.Concat(Enumerable.Range(0, 24).Select(h => plan[berth, h]?.Ship.Name[0] ?? '.'));

    private bool IsSafe(XElement berth, Ship ship, int hour) =>
        ITide.IsSafe(tide, double.Parse(berth["depth"], CultureInfo.InvariantCulture), ship.Draft, hour);

    private static int Length(XElement berth) => int.Parse(berth["length"], CultureInfo.InvariantCulture);
}
