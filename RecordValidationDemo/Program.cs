Console.WriteLine("Record Validation Demo");
Console.WriteLine("----------------------");

// Records can still enforce business rules.
// A record is not just a bag of data. It can validate values during construction.

TryCreateAccount("julia", "julia@example.com");
TryCreateAccount("", "missing.username@example.com");
TryCreateAccount("omar", "invalid-email");

void TryCreateAccount(string username, string email)
{
    try
    {
        var account = new UserAccount(username, email);
        Console.WriteLine($"Created account successfully: {account}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Could not create account for Username='{username}' and Email='{email}'.");
        Console.WriteLine($"Reason: {ex.Message}");
        Console.WriteLine();
    }
}

public record UserAccount
{
    public UserAccount(string username, string email)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            throw new ArgumentException("Username cannot be empty.", nameof(username));
        }

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            throw new ArgumentException("Email must contain '@'.", nameof(email));
        }

        Username = username;
        Email = email;
    }

    public string Username { get; }
    public string Email { get; }
}
