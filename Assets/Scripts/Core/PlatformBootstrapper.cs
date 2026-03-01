using UnityEngine;

/// <summary>
/// Runs before every other script (Script Execution Order = -100).
/// Detects the current platform and registers the correct concrete service
/// implementations into the Services locator.
///
/// This is the ONLY place in the codebase that knows which platform is active.
/// All other systems are platform-agnostic and talk only to the interfaces.
/// </summary>
public class PlatformBootstrapper : MonoBehaviour
{
    private void Awake()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        RegisterYandex();
#elif UNITY_ANDROID && !UNITY_EDITOR
        RegisterAndroid();
#else
        RegisterEditor();
#endif
        Debug.Log($"[PlatformBootstrapper] Services registered for: {Application.platform}");
    }

    // ─── Yandex Games (WebGL) ─────────────────────────────────────────────────
    private void RegisterYandex()
    {
        // TODO: Implement and register concrete Yandex services.
        // Services.Register<IAdService>(new YandexAdService());
        // Services.Register<ISaveService>(new YandexSaveService());
        // Services.Register<IIAPService>(new YandexIAPService());
        // Services.Register<ILocalizationService>(new YandexLocalizationService());
        Debug.Log("[PlatformBootstrapper] Yandex platform — services pending implementation.");
    }

    // ─── Android / Google Play ────────────────────────────────────────────────
    private void RegisterAndroid()
    {
        // TODO: Implement and register concrete Android services.
        // Services.Register<IAdService>(new AdMobService());
        // Services.Register<ISaveService>(new AndroidSaveService());
        // Services.Register<IIAPService>(new GooglePlayIAPService());
        // Services.Register<ILocalizationService>(new UnityLocalizationService());
        Debug.Log("[PlatformBootstrapper] Android platform — services pending implementation.");
    }

    // ─── Unity Editor (Development) ───────────────────────────────────────────
    private void RegisterEditor()
    {
        // Stub / mock implementations for in-editor play sessions.
        // Services.Register<IAdService>(new StubAdService());
        // Services.Register<ISaveService>(new PlayerPrefsSaveService());
        // Services.Register<ILocalizationService>(new StubLocalizationService());
        Debug.Log("[PlatformBootstrapper] Editor mode — stub services pending implementation.");
    }
}
