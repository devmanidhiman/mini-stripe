using System.Reflection;
using MiniStripe.Domain.ValueObjects;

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

}
