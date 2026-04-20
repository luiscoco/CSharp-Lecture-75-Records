Console.WriteLine("Record With Expression Demo");
Console.WriteLine("---------------------------");

// Nondestructive mutation means creating a new object based on an existing one
// while changing only the properties we want to update.
// The original record stays unchanged.

var originalOrder = new Order(5001, "Olivia Stone", "Pending", 125.50m);
var updatedOrder1 = originalOrder with { Status = "Processing" };
var updatedOrder2 = originalOrder with { Status = "Completed", TotalAmount = 140.00m };

PrintOrder("Original", originalOrder);
PrintOrder("Updated1", updatedOrder1);
PrintOrder("Updated2", updatedOrder2);

Console.WriteLine();
Console.WriteLine("Notice that the original order still has Status = Pending.");

void PrintOrder(string label, Order order)
{
    Console.WriteLine($"{label}: {order}");
}

public record Order(int OrderId, string CustomerName, string Status, decimal TotalAmount);
