using System.Reflection;
using MiniStripe.Domain.ValueObjects;
using System.Globalization;

namespace MiniStripe.Domain.Tests;

public class MoneyTests
{
    // Money is a value object: once constructed, it must never change.
    // Any setter (set, init, or private set) would allow mutation and break
    // equality/hashing. The compiler can't stop a setter being added back,
    // so this test fails if one ever is.
    [Fact]
    public void AllProperties_HaveNoSetters()
    {
        // Arrange & Act
        var moneyType = typeof(Money);
        var properties = moneyType.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
        // Assert
        Assert.NotEmpty(properties);
        Assert.All(properties, item => Assert.Null(item.SetMethod));
    }

    [Fact]
    public void Constructor_NegativeAmount_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Money(-0.01m, "usd"));
    }

    [Fact]
    public void Constructor_ZeroAmount_IsValid()
    {
        var money = new Money(0m, "usd");
        Assert.Equal(0m, money.Amount);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_NullOrWhitespaceCurrency_ThrowsArgumentException(string? currency)
    {
        Assert.Throws<ArgumentException>(() => new Money(1m, currency!));
    }

    [Fact]
    public void Constructor_ValidInput_KeepsAmountAndUppercasesCurrency()
    {
        var money = new Money(10.50m, "usd");
        Assert.Equal(10.50m, money.Amount);
        Assert.Equal("USD", money.Currency);
    }

    // Currency codes must uppercase identically on every machine. Under Turkish
    // culture, ToUpper() turns "i" into "İ", so "inr" would become "İNR".
    // Money must use invariant rules so the result is always "INR".

    [Fact]
    public void Constructor_UnderTurkishCulture_UppercasesCurrencyInvariantly()
    {

        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");
            var money = new Money(1000m, "inr");
            Assert.Equal("INR", money.Currency);

            
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

}
