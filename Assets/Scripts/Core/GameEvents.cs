using System;
using UnityEngine;

/// <summary>
/// Central static event bus for decoupled communication between game systems.
/// 
/// Rules:
///   - Events are fired by the system that owns the state change.
///   - Listeners subscribe/unsubscribe in their own OnEnable/OnDisable.
///   - No system should directly reference another system's MonoBehaviour — use events instead.
/// 
/// Current events:
///   OnLevelLoaded  — fired by LevelLoader after a level is fully built.
///   OnPlayerDied   — fired by PlayerController on death.
///   OnLevelComplete — fired by PlayerController when reaching the portal.
/// </summary>
public static class GameEvents
{
    /// <summary>Fired after LevelLoader fully builds the level Tilemap.</summary>
    public static event Action<LevelData> OnLevelLoaded;

    /// <summary>Fired when the player dies. Passes world position of death.</summary>
    public static event Action<Vector2> OnPlayerDied;

    /// <summary>Fired when the player reaches the exit portal. Passes next level ID.</summary>
    public static event Action<string> OnLevelComplete;

    // ─── Raise helpers ────────────────────────────────────────────────────────
    public static void RaiseLevelLoaded(LevelData data)       => OnLevelLoaded?.Invoke(data);
    public static void RaisePlayerDied(Vector2 position)      => OnPlayerDied?.Invoke(position);
    public static void RaiseLevelComplete(string nextLevelId) => OnLevelComplete?.Invoke(nextLevelId);
}
