// Books seats: finds a free seat with the required facilities
class Planner
{
    private readonly Seat[] seats;
    private Booking[] bookings = new Booking[4];
    private int count;
    private readonly Usage[] usage = new Usage[4];     // indexed by (int)Zone; 0 is unused

    public Planner(Seat[] seats)
    {
        this.seats = seats;
    }

    public bool TryBook(string reader, TimeSlot slot, Facilities required, Zone? zone, out Booking booking)
    {
        foreach (Seat seat in seats)
        {
            if (seat.Offers(required) && (zone is null || seat.Zone == zone) && IsFree(seat.Number, slot))
            {
                booking = new Booking(reader, seat.Number, slot);
                Add(booking);
                ref Usage zoneUsage = ref usage[(int)seat.Zone];   // the element itself
                zoneUsage.Add(slot);
                return true;
            }
        }
        booking = default;
        return false;
    }

    public void PrintBookings()
    {
        for (int i = 0; i < count; i++)
        {
            Booking b = bookings[i];
            Console.WriteLine($"  {b.Slot}  {b.Reader,-6} {FindSeat(b.SeatNumber)}");
        }
    }

    public void PrintUsage()
    {
        foreach (Zone zone in Enum.GetValues<Zone>())
        {
            Usage u = usage[(int)zone];                         // a copy is fine for reading
            Console.WriteLine($"  {zone,-9} bookings: {u.Bookings}, hours: {u.Minutes / 60.0:0.0}");
        }
    }

    private bool IsFree(int seatNumber, TimeSlot slot)
    {
        for (int i = 0; i < count; i++)
        {
            if (bookings[i].SeatNumber == seatNumber && bookings[i].Slot.Overlaps(slot))
            {
                return false;
            }
        }
        return true;
    }

    private void Add(Booking booking)
    {
        if (count == bookings.Length)
        {
            Array.Resize(ref bookings, bookings.Length * 2);
        }
        bookings[count++] = booking;
    }

    private Seat FindSeat(int number)
    {
        foreach (Seat seat in seats)
        {
            if (seat.Number == number)
            {
                return seat;
            }
        }
        throw new ArgumentException($"No seat {number}.", nameof(number));
    }
}
