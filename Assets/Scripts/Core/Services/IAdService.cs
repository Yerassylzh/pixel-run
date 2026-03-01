using System;

/// <summary>
/// Contract for all advertisement implementations.
/// 
/// Yandex (WebGL): wraps the Yandex Games JS SDK ad calls via Unity jslib bridge.
/// Android:        wraps AdMob Unity SDK.
/// 
/// Both implement this interface identically — the rest of the game never knows which one is active.
/// </summary>
public interface IAdService
{
    /// <summary>
    /// Show a full-screen interstitial ad (between levels, after death etc.).
    /// onClosed is guaranteed to fire even if the ad fails to load.
    /// </summary>
    void ShowInterstitial(Action onClosed = null);

    /// <summary>
    /// Show a rewarded ad. onCompleted fires only if the user watches it fully.
    /// onFailed fires if the ad could not be shown.
    /// </summary>
    void ShowRewarded(Action onCompleted, Action onFailed = null);

    /// <summary>True if an ad is loaded and ready to display immediately.</summary>
    bool IsReady { get; }
}
