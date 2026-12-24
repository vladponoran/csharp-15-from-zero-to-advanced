// Listing 19.14: silent copies of mutable structs: in parameters, readonly fields and ref readonly locals
Odometer car = new Odometer();
car.Drive(100);
Inspect(car);
Console.WriteLine($"after Inspect: {car.Kilometers} km, {car.Trips} trips");

Garage garage = new Garage();
garage.Spare.Drive(50);                       // the readonly field: a copy is changed
garage.Main.Drive(50);                        // the ordinary field changes
Console.WriteLine($"spare: {garage.Spare.Kilometers} km, main: {garage.Main.Kilometers} km");

Odometer[] fleet = new Odometer[1];
ref readonly Odometer first = ref fleet[0];   // a read-only alias of the element
first.Drive(10);                              // a copy again
Console.WriteLine($"fleet[0]: {fleet[0].Kilometers} km");

static void Inspect(in Odometer odometer)
{
    odometer.Drive(1);                        // compiles: runs on a copy of the argument
    Console.WriteLine($"inside Inspect: {odometer.Kilometers} km");
}

struct Odometer
{
    public int Kilometers;
    public int Trips;

    public void Drive(int distance)
    {
        Kilometers += distance;
        Trips++;
    }
}

class Garage
{
    public readonly Odometer Spare;
    public Odometer Main;
}
