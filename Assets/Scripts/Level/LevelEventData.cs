using System;
using UnityEngine;

/// <summary>
/// Data models for the level event system. These mirror the "events" and "actions"
/// arrays in the level JSON file exactly.
/// </summary>

// ─── Shared ──────────────────────────────────────────────────────────────────

[Serializable]
public class LevelRect
{
    public int x, y, w, h;
}

// ─── Events ──────────────────────────────────────────────────────────────────

[Serializable]
public class LevelEvent
{
    /// <summary>Unique identifier referenced by actions.</summary>
    public string id;

    /// <summary>
    /// Type of condition that fires this event.
    /// Supported: "playerEnterZone"
    /// </summary>
    public string type;

    /// <summary>If true, the event deactivates after firing once.</summary>
    public bool once = true;

    /// <summary>Used by "playerEnterZone" — the zone rect in tile units.</summary>
    public LevelRect zone;
}

// ─── Actions ─────────────────────────────────────────────────────────────────

[Serializable]
public class LevelAction
{
    /// <summary>Unique identifier for this action.</summary>
    public string id;

    /// <summary>ID of the LevelEvent this action subscribes to.</summary>
    public string @event;

    /// <summary>
    /// Type of action to perform.
    /// Supported: "slideTilesDown"
    /// </summary>
    public string type;

    /// <summary>Rectangle of tiles to operate on (tile units).</summary>
    public LevelRect rect;

    /// <summary>Movement speed in world units per second.</summary>
    public float speed = 4f;

    /// <summary>Seconds to wait before starting this action.</summary>
    public float delay = 0f;

    /// <summary>If true, remove all tiles in rect after the action completes.</summary>
    public bool thenDestroy = false;
}

// ─── LevelData extension ──────────────────────────────────────────────────────
// LevelData already exists in LevelData.cs — we extend it via partial class.

public partial class LevelData
{
    public LevelEvent[] events;
    public LevelAction[] actions;
}
