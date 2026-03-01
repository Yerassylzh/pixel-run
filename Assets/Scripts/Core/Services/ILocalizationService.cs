using System;

/// <summary>
/// Contract for all localization implementations.
/// 
/// Yandex (WebGL): reads player language from the Yandex SDK environment.
/// Android:        reads from Unity's Application.systemLanguage.
/// 
/// Keys are dot-separated strings matching entries in the localization JSON files,
/// e.g. "ui.play_button", "level.complete_title".
/// </summary>
public interface ILocalizationService
{
    /// <summary>The active language code, e.g. "en", "ru".</summary>
    string CurrentLanguage { get; }

    /// <summary>Look up a localized string by key. Returns the key itself if not found.</summary>
    string Get(string key);

    /// <summary>Fired when the player changes language at runtime.</summary>
    event Action<string> OnLanguageChanged;
}
