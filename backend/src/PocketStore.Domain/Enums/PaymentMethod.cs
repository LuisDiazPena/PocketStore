namespace PocketStore.Domain.Enums;

/// <summary>Mock payment methods accepted at checkout.</summary>
public enum PaymentMethod
{
    /// <summary>Simulated card payment, authorized at checkout.</summary>
    MockCard = 0,

    /// <summary>Cash on delivery; paid once delivered.</summary>
    CashOnDelivery = 1,
}
