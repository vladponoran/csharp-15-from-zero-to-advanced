using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Seat[] seats =
[
    new Seat(1, Zone.Main, Facilities.Power | Facilities.Lamp),
    new Seat(2, Zone.Main, Facilities.Power | Facilities.Window | Facilities.Quiet),
    new Seat(3, Zone.Gallery, Facilities.Window | Facilities.Quiet),
    new Seat(4, Zone.Gallery, Facilities.Power | Facilities.Quiet | Facilities.Lamp),
    new Seat(5, Zone.Basement, Facilities.Power | Facilities.Accessible),
];
Planner planner = new Planner(seats);

// reader, slot, required facilities, zone (or "any")
string[] requests =
[
    "Ana  09:00-11:00 Power,Quiet any",
    "Dan  10:00-12:00 Power,Quiet any",
    "Ioana 09:30-10:30 Quiet Gallery",
    "Mihai 10:00-13:00 Accessible any",
    "Radu 10:30-11:30 Power,Quiet any",
    "Elena 14:00-15:30 window any",
    "Vlad 08:00-09:00 Wifi any",
    "Sara 11:00-10:00 Power any",
    "Paul 09:00-10:00 Power Roof",
    "Ana  11:00-12:30 Power,Quiet any",
];

foreach (string request in requests)
{
    string[] parts = request.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    try
    {
        TimeSlot slot = TimeSlot.Parse(parts[1]);
        Facilities required = ParseFacilities(parts[2]);
        Zone? zone = parts[3] == "any" ? null : ParseZone(parts[3]);
        if (planner.TryBook(parts[0], slot, required, zone, out Booking booking))
        {
            Console.WriteLine($"{parts[0],-6} {slot}: seat {booking.SeatNumber}");
        }
        else
        {
            string where = zone is null ? "" : $" in {zone}";
            Console.WriteLine($"{parts[0],-6} {slot}: no free seat with {required}{where}");
        }
    }
    catch (Exception e) when (e is FormatException || e is ArgumentException)
    {
        Console.WriteLine($"{parts[0],-6} rejected: {e.Message}");
    }
}

Console.WriteLine("Bookings:");
planner.PrintBookings();
Console.WriteLine("Usage by zone:");
planner.PrintUsage();

static Facilities ParseFacilities(string text)
{
    // "Power,Quiet": the comma-separated form that Enum.TryParse accepts
    if (!Enum.TryParse(text, ignoreCase: true, out Facilities result) || (result & ~Facilities.All) != 0
        || !char.IsLetter(text[0]))
    {
        throw new FormatException($"Unknown facilities '{text}'.");
    }
    return result;
}

static Zone ParseZone(string text)
{
    if (!Enum.TryParse(text, ignoreCase: true, out Zone zone) || !Enum.IsDefined(zone) || !char.IsLetter(text[0]))
    {
        throw new FormatException($"Unknown zone '{text}'.");
    }
    return zone;
}
