using MiniStripe.Domain.Entities;
using MiniStripe.Domain.Enums;
using MiniStripe.Domain.ValueObjects;
using System.Reflection;
using System.Reflection.Metadata;

namespace MiniStripe.Domain.Tests;

public class PaymentIntentTests
{
    public static TheoryData<PaymentStatus, string> TerminalStatusActions => new TheoryData<PaymentStatus, string>()
    {
        {PaymentStatus.Completed, nameof(PaymentIntent.Confirm)},
        {PaymentStatus.Completed, nameof(PaymentIntent.Cancel)},
        {PaymentStatus.Completed, nameof(PaymentIntent.Fail)},
        {PaymentStatus.Failed, nameof(PaymentIntent.Confirm)},
        {PaymentStatus.Failed, nameof(PaymentIntent.Cancel)},
        {PaymentStatus.Failed, nameof(PaymentIntent.Fail)},
        {PaymentStatus.Cancelled, nameof(PaymentIntent.Confirm)},
        {PaymentStatus.Cancelled, nameof(PaymentIntent.Cancel)},
        {PaymentStatus.Cancelled, nameof(PaymentIntent.Fail)},
    };

    private static PaymentIntent CreateIntentIn(PaymentStatus status)
    {
        var paymentIntent = new PaymentIntent(new Money(100m, "USD"), Guid.NewGuid(), Guid.NewGuid());
        switch (status)
        {
            case PaymentStatus.Pending: break;                          // a new intent is already Pending
            case PaymentStatus.Completed: paymentIntent.Confirm(); break;
            case PaymentStatus.Failed: paymentIntent.Fail(); break;
            case PaymentStatus.Cancelled: paymentIntent.Cancel(); break;
            default: throw new ArgumentOutOfRangeException(nameof(status));
        }

        return paymentIntent;
    }

    private static void Attempt(PaymentIntent intent, string action)
    {
        switch (action)
        {
            case nameof(PaymentIntent.Confirm): intent.Confirm(); break;
            case nameof(PaymentIntent.Cancel): intent.Cancel(); break;
            case nameof(PaymentIntent.Fail): intent.Fail(); break;
            default: throw new ArgumentOutOfRangeException(nameof(action));
        }
    }

    [Theory]
    [MemberData(nameof(TerminalStatusActions))]
    public void AnyAction_FromTerminalStatus_ThrowsAndKeepsStatus(PaymentStatus startingStatus, string action)
    {
        var intent = CreateIntentIn(startingStatus);
        
        Assert.Throws<InvalidOperationException>(() => Attempt(intent, action));
        Assert.Equal(startingStatus, intent.Status);
    }

    // PaymentIntent is an entity: its state changes only through its own methods
    // (Confirm, Fail, Cancel). So no property may have a public setter. `init` or
    // `set` would let callers bypass those methods. `private set` is allowed,
    // because the methods need it (Status, CompletedAt).

    [Fact]
    public void AllProperties_HaveNoPublicSetter()
    {
        var paymentIntentType = typeof(PaymentIntent);
        var properties = paymentIntentType.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
        
        Assert.NotEmpty(properties);
        Assert.All(properties, p => 
            Assert.True(p.SetMethod is null || !p.SetMethod.IsPublic, 
                $"{p.Name} has a public setter"));
    }


    [Fact]
    public void Constructor_NewIntent_IsPendingWithNoCompletedAt()
    {
        var intent = new PaymentIntent(new Money(100m, "USD"), Guid.NewGuid(), Guid.NewGuid());

        Assert.Equal(PaymentStatus.Pending, intent.Status);
        Assert.Null(intent.CompletedAt);
    }

    public static TheoryData<string, PaymentStatus> PendingTransitions => new TheoryData<string, PaymentStatus>()
    {
        {nameof(PaymentIntent.Confirm), PaymentStatus.Completed},
        {nameof(PaymentIntent.Fail), PaymentStatus.Failed},
        {nameof(PaymentIntent.Cancel), PaymentStatus.Cancelled}

    };

    [Theory]
    [MemberData(nameof(PendingTransitions))]
    public void Action_FromPending_MovesToExpectedStatus(string action, PaymentStatus expected)
    {
        var intent = CreateIntentIn(PaymentStatus.Pending);
        Attempt(intent, action);

        Assert.Equal(expected, intent.Status);
        Assert.NotNull(intent.CompletedAt);
    }
}
