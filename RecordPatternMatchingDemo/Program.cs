Console.WriteLine("Record Pattern Matching Demo");
Console.WriteLine("----------------------------");

// Records work well with pattern matching because they are often used as simple,
// immutable data shapes that describe different cases in a problem domain.

Payment[] payments =
[
    new CashPayment(25.00m, "EUR"),
    new CardPayment(89.95m, "Maria Gomez", "1234"),
    new TransferPayment(1200.00m, "City Bank", "TRF-9081")
];

foreach (var payment in payments)
{
    Console.WriteLine(DescribePayment(payment));
}

string DescribePayment(Payment payment) =>
    payment switch
    {
        CashPayment cash => $"Cash payment of {cash.Amount:C} in {cash.Currency}.",
        CardPayment card => $"Card payment of {card.Amount:C} by {card.CardHolderName}, card ending in {card.Last4}.",
        TransferPayment transfer => $"Transfer payment of {transfer.Amount:C} from {transfer.BankName}, reference {transfer.ReferenceNumber}.",
        _ => "Unknown payment type."
    };

public abstract record Payment(decimal Amount);

public record CashPayment(decimal Amount, string Currency) : Payment(Amount);

public record CardPayment(decimal Amount, string CardHolderName, string Last4) : Payment(Amount);

public record TransferPayment(decimal Amount, string BankName, string ReferenceNumber) : Payment(Amount);
