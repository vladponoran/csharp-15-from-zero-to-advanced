// Exercise 52.2 (solution): a day with a rescue boat
using System.Globalization;
using System.Xml.Linq;
using Tides;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var harbor = new Harbor(XElement.Parse("""
    <harbor>
      <berth name="North" length="60" depth="4.0" />
      <berth name="Pier" length="120" depth="6.0" />
    </harbor>
    """), new TwelveHourTide(highWater: 6, range: 3));

List<Message> messages =
[
    with(capacity: 8),
    new Arrival(new Ferry("Alba", 82, 4.2, 60), 6, 3),
    new Arrival(new Freighter("Borealis", 110, 7.4, 300), 8, 2),
    new Arrival(new Yacht("Corina", 14, 2.1), 8, 5),
    "fog after 20:00",
    new Arrival(new Freighter("Delta", 110, 7.4, 280), 15, 4),
    new Arrival(new Ferry("Estrella", 180, 5.0, 200), 9, 2),
    new Cancellation("Alba"),
    new Arrival(new RescueBoat("Hope", 12, 1.1), 10, 2),
    new Question("pier", 17),
    new Question("north", 20),
    new Arrival(new Freighter("Fjord", 115, 9.5, 400), 10, 6),
];

foreach (Message message in messages)
{
    Console.WriteLine(Handle(message));
}
Console.WriteLine();
foreach (string berth in (string[])["north", "PIER"])
{
    Console.WriteLine($"{berth,-6}{harbor.Line(berth)}");
}

string Handle(Message message) => message switch
{
    Arrival arrival => $"{arrival.Ship.Name,-9} {Explain(harbor.Moor(arrival))}",
    Cancellation(var name) => $"{name,-9} does not come, {harbor.Cancel(name)} hours are free again",
    Question(var berth, var hour) => $"{berth} at {hour}:00? {harbor[berth, hour]?.Ship.Name ?? "nobody"}",
    string note => $"note: {note}",
    null => "an empty message",
};

static string Explain(Answer answer) => answer switch
{
    Mooring(var ship, var berth, var from, var to) => $"{berth}, {from}:00 to {to}:00, {Fee(ship) * (to - from)} euros",
    TooLong(var longest) => $"is too long, our longest berth has {longest} meters",
    TooDeep(var draft) => $"needs {draft + ITide.Reserve} meters of water, we never have that much",
    NoPlace(var first, var last) => $"finds no place for a start between {first}:00 and {last}:00",
    null => "gets no answer",
};

static int Fee(Ship ship) => ship switch
{
    Ferry(_, _, _, var cars) => 40 + cars / 2,
    Freighter { Containers: var containers } => 60 + containers,
    Yacht => 15,
    RescueBoat => 0,
};
