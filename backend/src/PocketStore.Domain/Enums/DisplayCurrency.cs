namespace PocketStore.Domain.Enums;

/// <summary>Currency the customer chose for display; charges are always settled in DOP.</summary>
public enum DisplayCurrency
{
    /// <summary>Dominican peso (RD$).</summary>
    DOP = 0,

    /// <summary>US dollar ($), converted with the snapshotted rate.</summary>
    USD = 1,
}
