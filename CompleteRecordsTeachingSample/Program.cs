PrintSection("1. Basic Record");

// A basic record can be declared with named properties.
var person = new Person { FirstName = "Emily", LastName = "Turner" };
Console.WriteLine(person);

PrintSection("2. Positional Record");

// A positional record is a concise way to define data and a constructor together.
var product = new Product(10, "Notebook", 4.99m);
Console.WriteLine(product);
Console.WriteLine($"Product name: {product.Name}");

PrintSection("3. Value Equality");

var customer1 = new Customer(1, "Leo Martin", "leo@example.com");
var customer2 = new Customer(1, "Leo Martin", "leo@example.com");
Console.WriteLine($"customer1 == customer2: {customer1 == customer2}");
Console.WriteLine($"customer1.Equals(customer2): {customer1.Equals(customer2)}");

PrintSection("4. Immutability");

// In this demo, the employee record is treated as immutable.
var employee = new Employee(200, "Grace Hall", "Finance");
Console.WriteLine($"Original employee: {employee}");

PrintSection("5. With Expressions");

// with creates a new record and changes only selected values.
var originalOrder = new Order(9001, "Daniel Reed", "Pending", 250.00m);
var shippedOrder = originalOrder with { Status = "Shipped" };
Console.WriteLine($"Original order: {originalOrder}");
Console.WriteLine($"Updated order : {shippedOrder}");

PrintSection("6. Records vs Normal Classes");

var bookRecord1 = new BookRecord("The Clean Coder", "Robert C. Martin", 2011);
var bookRecord2 = new BookRecord("The Clean Coder", "Robert C. Martin", 2011);
var bookClass1 = new BookClass("The Clean Coder", "Robert C. Martin", 2011);
var bookClass2 = new BookClass("The Clean Coder", "Robert C. Martin", 2011);

Console.WriteLine($"BookRecord equality: {bookRecord1 == bookRecord2}");
Console.WriteLine($"BookClass equality : {bookClass1 == bookClass2}");
Console.WriteLine($"BookRecord output  : {bookRecord1}");
Console.WriteLine($"BookClass output   : {bookClass1}");

PrintSection("7. Record with Computed Property");

var rectangle = new Rectangle(8, 5);
Console.WriteLine(rectangle);
Console.WriteLine($"Computed Area: {rectangle.Area}");

PrintSection("Final Summary");

Console.WriteLine("What records are: Special C# types designed for modeling data.");
Console.WriteLine("Why they are useful: They reduce boilerplate and provide value equality, readable output, and easy copying.");
Console.WriteLine("When to use them: Use records when the object mainly represents data rather than identity-driven behavior.");

void PrintSection(string title)
{
    Console.WriteLine();
    Console.WriteLine(title);
    Console.WriteLine(new string('=', title.Length));
}

public record Person
{
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
}

public record Product(int Id, string Name, decimal Price);

public record Customer(int Id, string Name, string Email);

public record Employee(int Id, string Name, string Department);

public record Order(int OrderId, string CustomerName, string Status, decimal TotalAmount);

public record BookRecord(string Title, string Author, int Year);

public class BookClass
{
    public BookClass(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    public string Title { get; }
    public string Author { get; }
    public int Year { get; }
}

public record Rectangle(double Width, double Height)
{
    public double Area => Width * Height;
}
