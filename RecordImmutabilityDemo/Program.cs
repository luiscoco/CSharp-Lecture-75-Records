Console.WriteLine("Record Immutability Demo");
Console.WriteLine("------------------------");

// Immutability means that once an object is created, we do not change its values directly.
// This helps make programs easier to understand because data does not change unexpectedly.

var employee = new Employee(101, "Lena Brooks", "Sales");

Console.WriteLine("Original employee:");
Console.WriteLine(employee);

Console.WriteLine();
Console.WriteLine("Instead of modifying the existing record, create a new version:");
var movedEmployee = employee with { Department = "Research" };

Console.WriteLine($"Original: {employee}");
Console.WriteLine($"Updated : {movedEmployee}");

Console.WriteLine();
Console.WriteLine("Real-world note: Immutable objects are safer because shared data cannot be changed accidentally by another part of the application.");

public record Employee(int Id, string Name, string Department);
