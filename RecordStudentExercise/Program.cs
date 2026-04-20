Console.WriteLine("Record Student Exercise");
Console.WriteLine("-----------------------");

Console.WriteLine("Part 1 - First complete example");
var starterMovie = new Movie("Interstellar", "Christopher Nolan", 2014, 8.7);
PrintMovie(starterMovie);

Console.WriteLine();
Console.WriteLine("Part 2 - Guided exercises");
Console.WriteLine("1. Create two equal Movie records and compare them.");
Console.WriteLine("2. Use with to create an updated movie rating.");
Console.WriteLine("3. Print all movie information in a clean format.");

// TODO: Exercise 1
// Create two Movie records with the same values.
// Compare them with == and Equals().
// Example:
// var movie1 = new Movie("Inception", "Christopher Nolan", 2010, 8.8);
// var movie2 = new Movie("Inception", "Christopher Nolan", 2010, 8.8);
// Console.WriteLine(movie1 == movie2);

// TODO: Exercise 2
// Use with to create a new Movie based on an existing one,
// but change only the Rating property.

// TODO: Exercise 3
// Call PrintMovie(...) for each movie to display the information neatly.

Console.WriteLine();
Console.WriteLine("Part 3 - Full solution");

var movieA = new Movie("Inception", "Christopher Nolan", 2010, 8.8);
var movieB = new Movie("Inception", "Christopher Nolan", 2010, 8.8);
var updatedMovie = movieA with { Rating = 9.0 };

Console.WriteLine($"movieA == movieB: {movieA == movieB}");
Console.WriteLine($"movieA.Equals(movieB): {movieA.Equals(movieB)}");
Console.WriteLine();

PrintMovie(movieA);
PrintMovie(movieB);
PrintMovie(updatedMovie);

void PrintMovie(Movie movie)
{
    Console.WriteLine(
        $"Title: {movie.Title} | Director: {movie.Director} | Year: {movie.Year} | Rating: {movie.Rating}");
}

public record Movie(string Title, string Director, int Year, double Rating);
