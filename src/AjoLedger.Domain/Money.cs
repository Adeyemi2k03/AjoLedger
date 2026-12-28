namespace AjoLedger.Domain;

public readonly record struct Money
{
    public long AmountMinor { get; }
    public string Currency { get; }

    public Money(long amountMinor, string currency)
    {
        if (currency != "NGN")
        {
            throw new ArgumentException("Only NGN is supported", nameof(currency));
        }

        AmountMinor = amountMinor;
        Currency = currency;
    }

    public static Money operator +(Money a, Money b)
    {
        EnsureValid(a, b);
        return new Money(checked(a.AmountMinor + b.AmountMinor), a.Currency);
    }

    public static Money operator -(Money a, Money b)
    {
        EnsureValid(a, b);
        return new Money(checked(a.AmountMinor - b.AmountMinor), a.Currency);
    }

    private static void EnsureValid(Money a, Money b)
    {
        // default(Money) never runs the constructor, so its currency is null
        if (a.Currency is null || b.Currency is null)
        {
            throw new InvalidOperationException("Money was not initialised");
        }
    }
}
