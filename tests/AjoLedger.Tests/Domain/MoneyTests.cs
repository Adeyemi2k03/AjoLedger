using AjoLedger.Domain;
using Xunit;

namespace AjoLedger.Tests.Domain;

public class MoneyTests
{
    [Fact]
    public void Keeps_amount_in_kobo_with_its_currency()
    {
        var money = new Money(500_000, "NGN");

        Assert.Equal(500_000, money.AmountMinor);
        Assert.Equal("NGN", money.Currency);
    }

    [Theory]
    [InlineData("")]
    [InlineData("ngn")]
    [InlineData("NAIRA")]
    [InlineData("USD")] // v1 is naira only
    public void Rejects_unsupported_currency(string currency)
    {
        Assert.Throws<ArgumentException>(() => new Money(100, currency));
    }

    [Fact]
    public void Adds_and_subtracts()
    {
        var a = new Money(700, "NGN");
        var b = new Money(300, "NGN");

        Assert.Equal(new Money(1000, "NGN"), a + b);
        Assert.Equal(new Money(400, "NGN"), a - b);
    }

    // balances can go below zero, e.g. a member who has received the pot early
    [Fact]
    public void Allows_negative_results()
    {
        var result = new Money(100, "NGN") - new Money(300, "NGN");

        Assert.Equal(-200, result.AmountMinor);
    }

    [Fact]
    public void Overflow_throws_instead_of_wrapping_around()
    {
        var max = new Money(long.MaxValue, "NGN");

        Assert.Throws<OverflowException>(() => max + new Money(1, "NGN"));
    }

    // default(Money) skips the constructor, so it must not pass as real money
    [Fact]
    public void Default_value_cannot_be_used_in_arithmetic()
    {
        Assert.Throws<InvalidOperationException>(() => default(Money) + new Money(1, "NGN"));
    }
}
