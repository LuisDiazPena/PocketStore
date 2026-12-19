using PocketStore.Domain.Common;
using PocketStore.Domain.Exceptions;
using PocketStore.Domain.Services;

namespace PocketStore.Domain.Entities;

/// <summary>Singleton row with store-wide pricing parameters, editable by admins.</summary>
public sealed class StoreSettings : Entity
{
    /// <summary>The fixed id of the only settings row.</summary>
    public static readonly Guid SingletonId = new("00000000-0000-0000-0000-000000000001");

    /// <summary>Default tax rate (ITBIS 18%).</summary>
    public const decimal DefaultTaxRate = 0.18m;

    /// <summary>Default shipping fee per vendor in DOP.</summary>
    public const decimal DefaultShippingFeePerVendor = 250.00m;

    /// <summary>Default free-shipping threshold in DOP.</summary>
    public const decimal DefaultFreeShippingThreshold = 3000.00m;

    private StoreSettings()
        : base(SingletonId)
    {
    }

    /// <summary>Gets the tax rate (fraction, e.g. 0.18).</summary>
    public decimal TaxRate { get; private set; }

    /// <summary>Gets the shipping fee charged per vendor.</summary>
    public decimal ShippingFeePerVendor { get; private set; }

    /// <summary>Gets the vendor subtotal from which shipping is free.</summary>
    public decimal FreeShippingThreshold { get; private set; }

    /// <summary>Gets DOP per 1 USD, for display conversion.</summary>
    public decimal UsdToDopRate { get; private set; }

    /// <summary>Gets the optimistic concurrency token, set by the database.</summary>
    public byte[] RowVersion { get; private set; } = [];

    /// <summary>Creates the settings row with the default parameters.</summary>
    /// <param name="usdToDopRate">Initial exchange rate.</param>
    /// <returns>The settings.</returns>
    public static StoreSettings CreateDefault(decimal usdToDopRate)
    {
        var settings = new StoreSettings();
        settings.Update(DefaultTaxRate, DefaultShippingFeePerVendor, DefaultFreeShippingThreshold, usdToDopRate);
        return settings;
    }

    /// <summary>Updates every parameter.</summary>
    /// <param name="taxRate">Tax rate in [0, 1).</param>
    /// <param name="shippingFeePerVendor">Non-negative fee.</param>
    /// <param name="freeShippingThreshold">Non-negative threshold.</param>
    /// <param name="usdToDopRate">Positive exchange rate.</param>
    /// <exception cref="DomainValidationException">A value is out of range.</exception>
    public void Update(decimal taxRate, decimal shippingFeePerVendor, decimal freeShippingThreshold, decimal usdToDopRate)
    {
        if (taxRate is < 0 or >= 1)
        {
            throw new DomainValidationException("The tax rate must be between 0 and 1.");
        }

        if (usdToDopRate <= 0)
        {
            throw new DomainValidationException("The exchange rate must be greater than zero.");
        }

        TaxRate = taxRate;
        ShippingFeePerVendor = Guard.Amount(shippingFeePerVendor, nameof(ShippingFeePerVendor));
        FreeShippingThreshold = Guard.Amount(freeShippingThreshold, nameof(FreeShippingThreshold));
        UsdToDopRate = usdToDopRate;
    }

    /// <summary>Builds the parameters for <see cref="OrderPricingCalculator"/>.</summary>
    /// <returns>The pricing settings.</returns>
    public PricingSettings ToPricingSettings() => new(TaxRate, ShippingFeePerVendor, FreeShippingThreshold);
}
