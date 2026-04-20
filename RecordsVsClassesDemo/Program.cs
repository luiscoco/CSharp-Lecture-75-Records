Console.WriteLine("Records vs Classes Demo");
Console.WriteLine("-----------------------");

var bookRecord1 = new BookRecord("Clean Code", "Robert C. Martin", 2008);
var bookRecord2 = new BookRecord("Clean Code", "Robert C. Martin", 2008);

var bookClass1 = new BookClass("Clean Code", "Robert C. Martin", 2008);
var bookClass2 = new BookClass("Clean Code", "Robert C. Martin", 2008);

Console.WriteLine("Record objects:");
Console.WriteLine(bookRecord1);
Console.WriteLine(bookRecord2);

Console.WriteLine();
Console.WriteLine("Class objects:");
Console.WriteLine(bookClass1);
Console.WriteLine(bookClass2);

Console.WriteLine();
Console.WriteLine("Equality behavior:");
Console.WriteLine($"bookRecord1 == bookRecord2: {bookRecord1 == bookRecord2}");
Console.WriteLine($"bookRecord1.Equals(bookRecord2): {bookRecord1.Equals(bookRecord2)}");
Console.WriteLine($"bookClass1 == bookClass2: {bookClass1 == bookClass2}");
Console.WriteLine($"bookClass1.Equals(bookClass2): {bookClass1.Equals(bookClass2)}");

Console.WriteLine();
Console.WriteLine("ToString() output:");
Console.WriteLine($"BookRecord ToString(): {bookRecord1}");
Console.WriteLine($"BookClass ToString(): {bookClass1}");

// Records are a better choice when the object mainly represents data
// and you want built-in value equality and readable output.
// Classes are a better choice when the object has identity, changing state,
// or more complex behavior that is not mainly about carrying data.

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
