// A seat of the reading room: a small, immutable value
readonly struct Seat(int number, Zone zone, Facilities facilities)
{
    public int Number { get; } = number;
    public Zone Zone { get; } = zone;
    public Facilities Facilities { get; } = facilities;

    public bool Offers(Facilities required) => (Facilities & required) == required;

    public override string ToString() => $"seat {Number} ({Zone}: {Facilities})";
}

// A booking of one seat for one slot
readonly struct Booking(string reader, int seatNumber, TimeSlot slot)
{
    public string Reader { get; } = reader;
    public int SeatNumber { get; } = seatNumber;
    public TimeSlot Slot { get; } = slot;
}

// Statistics of one zone: a mutable struct, changed only in place
struct Usage
{
    public int Bookings;
    public int Minutes;

    public void Add(TimeSlot slot)
    {
        Bookings++;
        Minutes += slot.Minutes;
    }
}
