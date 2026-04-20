Console.WriteLine("Record Methods Demo");
Console.WriteLine("-------------------");

// Records are not limited to just storing data.
// They can also include computed properties and methods.

var smallRectangle = new Rectangle(3, 4);
var mediumRectangle = new Rectangle(5.5, 2);
var largeRectangle = new Rectangle(10, 8);

var rectangles = new[] { smallRectangle, mediumRectangle, largeRectangle };

foreach (var rectangle in rectangles)
{
    Console.WriteLine($"Width: {rectangle.Width}, Height: {rectangle.Height}, Area: {rectangle.Area}");
    Console.WriteLine(rectangle.Describe());
    Console.WriteLine();
}

public record Rectangle(double Width, double Height)
{
    public double Area => Width * Height;

    public string Describe()
    {
        return $"This rectangle is {Width} units wide, {Height} units high, and has an area of {Area}.";
    }
}
