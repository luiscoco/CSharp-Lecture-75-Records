Console.WriteLine("School Records Mini Project");
Console.WriteLine("---------------------------");

// This mini project uses records in a simple school domain.
// Each record models a clear piece of data in the system.

var student1 = new Student(1, "Noah Carter", "noah@example.com");
var student2 = new Student(1, "Noah Carter", "noah@example.com");
var student3 = new Student(2, "Ella Brown", "ella@example.com");

var course1 = new Course(101, "Introduction to C# Records", 6);
var course2 = new Course(102, "Pattern Matching Basics", 4);

var enrollments = new[]
{
    new Enrollment(student1, course1, new DateTime(2026, 4, 15)),
    new Enrollment(student3, course2, new DateTime(2026, 4, 18))
};

Console.WriteLine("Enrollment details:");
foreach (var enrollment in enrollments)
{
    Console.WriteLine(
        $"{enrollment.Student.Name} enrolled in {enrollment.Course.Title} " +
        $"({enrollment.Course.DurationHours} hours) on {enrollment.EnrollmentDate:yyyy-MM-dd}");
}

Console.WriteLine();
Console.WriteLine("Student equality:");
Console.WriteLine($"student1 == student2: {student1 == student2}");
Console.WriteLine($"student1.Equals(student2): {student1.Equals(student2)}");

Console.WriteLine();
Console.WriteLine("Updating a student email with a with expression:");
var updatedStudent = student1 with { Email = "noah.carter@school.edu" };
Console.WriteLine($"Original student: {student1}");
Console.WriteLine($"Updated student : {updatedStudent}");

public record Student(int Id, string Name, string Email);

public record Course(int Id, string Title, int DurationHours);

public record Enrollment(Student Student, Course Course, DateTime EnrollmentDate);
