using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Static Service Locator — a single registry for all platform-specific services.
/// 
/// How it works:
///   1. PlatformBootstrapper registers the correct implementation for each interface at boot.
///   2. Any system calls Services.Get&lt;IMyService&gt;() to retrieve and use it.
///   3. The caller never knows which platform it's on — only the interface matters.
/// 
/// Usage:
///   Services.Register&lt;IAdService&gt;(new YandexAdService());
///   Services.Get&lt;IAdService&gt;().ShowRewardedAd(...);
/// </summary>
public static class Services
{
    private static readonly Dictionary<Type, object> _registry = new Dictionary<Type, object>();

    /// <summary>Register a concrete implementation for interface T.</summary>
    public static void Register<T>(T implementation) where T : class
    {
        Type key = typeof(T);
        if (_registry.ContainsKey(key))
        {
            Debug.LogWarning($"[Services] Overwriting existing registration for {key.Name}.");
        }
        _registry[key] = implementation;
    }

    /// <summary>Retrieve the registered implementation for interface T.</summary>
    public static T Get<T>() where T : class
    {
        Type key = typeof(T);
        if (_registry.TryGetValue(key, out object service))
        {
            return (T)service;
        }

        Debug.LogError($"[Services] No implementation registered for {key.Name}. " +
                       $"Did PlatformBootstrapper run before this call?");
        return null;
    }

    /// <summary>Returns true if an implementation for T has been registered.</summary>
    public static bool IsRegistered<T>() where T : class => _registry.ContainsKey(typeof(T));

    /// <summary>Clears all registrations. Useful for testing or scene reloads.</summary>
    public static void Clear() => _registry.Clear();
}
