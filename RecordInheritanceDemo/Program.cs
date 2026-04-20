Console.WriteLine("Record Inheritance Demo");
Console.WriteLine("-----------------------");

// Records can inherit from other records.
// The base record holds shared data, and the derived records add their own details.

Vehicle[] vehicles =
[
    new Car("Toyota", "Corolla", 4),
    new Car("Mini", "Cooper", 2),
    new Motorcycle("Honda", "CB500F", false),
    new Motorcycle("BMW", "R 1250 GS", true)
];

foreach (var vehicle in vehicles)
{
    Console.WriteLine(vehicle);
    Console.WriteLine(DescribeVehicle(vehicle));
    Console.WriteLine();
}

string DescribeVehicle(Vehicle vehicle) =>
    vehicle switch
    {
        Car { NumberOfDoors: 2 } car => $"{car.Brand} {car.Model} is a sporty car with {car.NumberOfDoors} doors.",
        Car car => $"{car.Brand} {car.Model} is a car with {car.NumberOfDoors} doors.",
        Motorcycle { HasTopCase: true } motorcycle => $"{motorcycle.Brand} {motorcycle.Model} is a motorcycle with a top case.",
        Motorcycle motorcycle => $"{motorcycle.Brand} {motorcycle.Model} is a motorcycle without a top case.",
        _ => "Unknown vehicle."
    };

public record Vehicle(string Brand, string Model);

public record Car(string Brand, string Model, int NumberOfDoors) : Vehicle(Brand, Model);

public record Motorcycle(string Brand, string Model, bool HasTopCase) : Vehicle(Brand, Model);
