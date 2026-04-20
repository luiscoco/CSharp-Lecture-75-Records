Console.WriteLine("Refactor Class to Record Demo");
Console.WriteLine("-----------------------------");

// Step 1: Start with a traditional class.
// A class usually needs a constructor and separate property declarations.

var addressClass1 = new AddressClass("123 Main Street", "Madrid", "28001");
var addressClass2 = new AddressClass("123 Main Street", "Madrid", "28001");
var addressClass3 = new AddressClass("8 Oak Avenue", "Seville", "41001");

Console.WriteLine("Traditional class objects:");
PrintAddressClass(addressClass1);
PrintAddressClass(addressClass2);
PrintAddressClass(addressClass3);
Console.WriteLine($"Direct ToString() from class: {addressClass1}");

Console.WriteLine();
Console.WriteLine("Class equality behavior:");
Console.WriteLine($"addressClass1 == addressClass2: {addressClass1 == addressClass2}");
Console.WriteLine($"addressClass1.Equals(addressClass2): {addressClass1.Equals(addressClass2)}");

// Step 2: Refactor the same idea into a record.
// The record version is shorter and gives value equality plus readable output by default.

var addressRecord1 = new AddressRecord("123 Main Street", "Madrid", "28001");
var addressRecord2 = new AddressRecord("123 Main Street", "Madrid", "28001");
var addressRecord3 = new AddressRecord("8 Oak Avenue", "Seville", "41001");

Console.WriteLine();
Console.WriteLine("Record objects:");
Console.WriteLine(addressRecord1);
Console.WriteLine(addressRecord2);
Console.WriteLine(addressRecord3);

Console.WriteLine();
Console.WriteLine("Record equality behavior:");
Console.WriteLine($"addressRecord1 == addressRecord2: {addressRecord1 == addressRecord2}");
Console.WriteLine($"addressRecord1.Equals(addressRecord2): {addressRecord1.Equals(addressRecord2)}");

Console.WriteLine();
Console.WriteLine("Refactoring result:");
Console.WriteLine("The record version is more compact, easier to read, and better for data-focused models.");

void PrintAddressClass(AddressClass address)
{
    Console.WriteLine($"{address.Street}, {address.City} {address.ZipCode}");
}

public class AddressClass
{
    public AddressClass(string street, string city, string zipCode)
    {
        Street = street;
        City = city;
        ZipCode = zipCode;
    }

    public string Street { get; }
    public string City { get; }
    public string ZipCode { get; }
}

public record AddressRecord(string Street, string City, string ZipCode);

// Summary: "When should I use a record?"
// Use a record when the object mostly represents data, should be easy to compare by value,
// and benefits from concise syntax and readable output.
