// Exercise 35.5: a parking lot: one operation as an abstract member, the others as switches
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Vehicle[] arrivals = [new Car("B-101-ABC", Electric: false), new Car("CJ-22-EVS", Electric: true),
                      new Motorcycle("IS-7-MOT"), new Van("TM-9-VAN", Tons: 3.2), new Bus("B-500-BUS", Seats: 52)];
foreach (Vehicle vehicle in arrivals)
{
    Console.WriteLine($"{vehicle.Plate,-10} {Describe(vehicle),-22} {vehicle.HourlyRate,5:0.00}/h  " +
                      $"3h: {Fee(vehicle, hours: 3),6:0.00}  spot: {Spot(vehicle, freeChargers: 1)}");
}

// Where to park depends on the lot, not only on the vehicle: a switch outside the records
static string Spot(Vehicle vehicle, int freeChargers) => (vehicle, freeChargers) switch
{
    (Car { Electric: true }, > 0) => "charging bay",
    (Car or Motorcycle, _) => "level 1",
    (Van { Tons: > 3.5 }, _) => "refused: too heavy",
    (Van or Bus, _) => "ground floor, wide bay",
};

// The fee uses the rate that each vehicle carries, and rules of the lot on top of it
static decimal Fee(Vehicle vehicle, int hours) => vehicle switch
{
    Car { Electric: true } => vehicle.HourlyRate * Math.Max(0, hours - 1),     // first hour free
    _ => vehicle.HourlyRate * hours,
};

static string Describe(Vehicle vehicle) => vehicle switch
{
    Car(_, true) => "electric car",
    Car => "car",
    Motorcycle => "motorcycle",
    Van(_, var tons) => $"van, {tons} t",
    Bus(_, var seats) => $"bus, {seats} seats",
};

// The rate belongs to the vehicle: every new kind of vehicle must say what it pays
closed record Vehicle(string Plate)
{
    public abstract decimal HourlyRate { get; }
}
sealed record Car(string Plate, bool Electric) : Vehicle(Plate)
{
    public override decimal HourlyRate => 2.00m;
}
sealed record Motorcycle(string Plate) : Vehicle(Plate)
{
    public override decimal HourlyRate => 0.80m;
}
sealed record Van(string Plate, double Tons) : Vehicle(Plate)
{
    public override decimal HourlyRate => 3.50m;
}
sealed record Bus(string Plate, int Seats) : Vehicle(Plate)                    // added in (b)
{
    public override decimal HourlyRate => 6.00m;
}
