Console.WriteLine("Positional Records Demo");
Console.WriteLine("-----------------------");

// A positional record is a compact way to declare a record and its main values.
// The constructor parameters automatically become public properties.
// This is very convenient when the object is mostly used to carry data.

var keyboard = new Product(1, "Mechanical Keyboard", 79.99m);
var mouse = new Product(2, "Wireless Mouse", 24.50m);
var monitor = new Product(3, "27-inch Monitor", 199.00m);

var products = new[] { keyboard, mouse, monitor };

Console.WriteLine("Products printed directly:");
foreach (var product in products)
{
    Console.WriteLine(product);
}

Console.WriteLine();
Console.WriteLine("Accessing individual properties:");
Console.WriteLine($"Keyboard name: {keyboard.Name}");
Console.WriteLine($"Mouse price: {mouse.Price:C}");
Console.WriteLine($"Monitor id: {monitor.Id}");

// Compared to a traditional class, a positional record is shorter because
// the constructor and properties are created in one line.
// A traditional class usually needs separate property declarations plus a constructor.

public record Product(int Id, string Name, decimal Price);
