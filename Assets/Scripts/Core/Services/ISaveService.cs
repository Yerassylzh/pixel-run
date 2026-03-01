/// <summary>
/// Contract for all save/load implementations.
/// 
/// Yandex (WebGL): stores data in Yandex cloud saves (playerData JS object).
/// Android:        stores data in Unity PlayerPrefs, optionally in Google Play cloud.
/// 
/// Data is serialized to JSON before saving — T can be any serializable type.
/// </summary>
public interface ISaveService
{
    /// <summary>Persist a value under the given key.</summary>
    void Save<T>(string key, T value);

    /// <summary>Load a value by key. Returns defaultValue if key doesn't exist.</summary>
    T Load<T>(string key, T defaultValue = default);

    /// <summary>True if the key exists in storage.</summary>
    bool Has(string key);

    /// <summary>Delete a single key.</summary>
    void Delete(string key);

    /// <summary>Wipe all saved data. Use with caution.</summary>
    void DeleteAll();
}
