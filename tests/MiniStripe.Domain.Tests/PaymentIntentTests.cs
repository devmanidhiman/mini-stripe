using MiniStripe.Domain.Entities;
using MiniStripe.Domain.Enums;
using MiniStripe.Domain.ValueObjects;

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
}
