Console.WriteLine("Record Basics Demo");
Console.WriteLine("------------------");

// A record is a special reference type in C# that is designed to represent data.
// Records are useful when the main purpose of an object is to store related values.
// They also generate a readable ToString() automatically, which is helpful for demos.

var person1 = new Person { FirstName = "Ana", LastName = "Lopez" };
var person2 = new Person { FirstName = "David", LastName = "Nguyen" };
var person3 = new Person { FirstName = "Sara", LastName = "Patel" };

var people = new[] { person1, person2, person3 };

Console.WriteLine("Printing individual property values:");
foreach (var person in people)
{
    Console.WriteLine($"FirstName: {person.FirstName}, LastName: {person.LastName}");
}

Console.WriteLine();
Console.WriteLine("Printing the whole record directly:");
foreach (var person in people)
{
    Console.WriteLine(person);
}

public record Person
{
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
}

// Summary:
// Records are useful because they reduce boilerplate code, print nicely by default,
// and are a great fit for simple data models such as people, products, or settings.
