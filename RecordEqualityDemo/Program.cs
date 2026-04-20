Console.WriteLine("Record Equality Demo");
Console.WriteLine("--------------------");

var customer1 = new Customer { Id = 1, Name = "Maria Gomez", Email = "maria@example.com" };
var customer2 = new Customer { Id = 1, Name = "Maria Gomez", Email = "maria@example.com" };
var customer3 = new Customer { Id = 2, Name = "Noah Carter", Email = "noah@example.com" };

Console.WriteLine("Record comparisons:");
Console.WriteLine($"ReferenceEquals(customer1, customer2): {ReferenceEquals(customer1, customer2)}");
Console.WriteLine($"customer1 == customer2: {customer1 == customer2}");
Console.WriteLine($"customer1.Equals(customer2): {customer1.Equals(customer2)}");
Console.WriteLine($"customer1 == customer3: {customer1 == customer3}");
Console.WriteLine($"customer1.Equals(customer3): {customer1.Equals(customer3)}");

Console.WriteLine();
Console.WriteLine("Why can two different record objects still be equal?");
Console.WriteLine("Because records compare their stored values, not just their memory location.");

Console.WriteLine();
var customerClass1 = new CustomerClass { Id = 1, Name = "Maria Gomez", Email = "maria@example.com" };
var customerClass2 = new CustomerClass { Id = 1, Name = "Maria Gomez", Email = "maria@example.com" };
var customerClass3 = new CustomerClass { Id = 2, Name = "Noah Carter", Email = "noah@example.com" };

Console.WriteLine("Class comparisons:");
Console.WriteLine($"ReferenceEquals(customerClass1, customerClass2): {ReferenceEquals(customerClass1, customerClass2)}");
Console.WriteLine($"customerClass1 == customerClass2: {customerClass1 == customerClass2}");
Console.WriteLine($"customerClass1.Equals(customerClass2): {customerClass1.Equals(customerClass2)}");
Console.WriteLine($"customerClass1 == customerClass3: {customerClass1 == customerClass3}");
Console.WriteLine($"customerClass1.Equals(customerClass3): {customerClass1.Equals(customerClass3)}");

Console.WriteLine();
Console.WriteLine("Behavior difference:");
Console.WriteLine("Records use value equality by default, while normal classes use reference equality by default.");

// Even though customer1 and customer2 are two separate objects, records consider them equal
// because their Id, Name, and Email values are exactly the same.

public record Customer
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
}

public class CustomerClass
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
