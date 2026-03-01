using System;

/// <summary>
/// Contract for all in-app purchase implementations.
/// 
/// Yandex (WebGL): uses Yandex Payments JS SDK.
/// Android:        uses Unity IAP package with Google Play billing.
/// 
/// Product IDs must match exactly what is configured in the store dashboard.
/// </summary>
public interface IIAPService
{
    /// <summary>Initiate a purchase flow for the given product ID.</summary>
    void Purchase(string productId, Action onSuccess, Action<string> onFailed = null);

    /// <summary>Returns true if a non-consumable product has been purchased.</summary>
    bool IsPurchased(string productId);

    /// <summary>
    /// Restore previously purchased products (required by Apple/Google store policy).
    /// </summary>
    void RestorePurchases(Action onComplete = null);
}
