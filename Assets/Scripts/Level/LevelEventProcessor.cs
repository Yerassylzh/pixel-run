using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Reads the events and actions arrays from the loaded LevelData.
/// For each event, creates an invisible trigger zone that Unity detects via physics.
/// When a zone is entered, raises the event — all subscribed actions execute.
///
/// No per-frame scanning. Zone detection is handled by Unity's physics callbacks.
/// </summary>
public class LevelEventProcessor : MonoBehaviour
{
    [Header("References")]
    [Tooltip("The foreground Tilemap that actions operate on.")]
    public Tilemap targetTilemap;

    [Tooltip("The player Transform. Set automatically if tag 'Player' exists.")]
    public Transform playerTransform;

    public float blockSize = 1f;

    // ─── Private state ────────────────────────────────────────────────────────
    private readonly Dictionary<string, LevelEvent> _events = new();
    private readonly Dictionary<string, bool> _firedOnce   = new();
    private readonly Dictionary<string, List<LevelAction>> _actionMap = new();

    // Stored after level load — needed to convert image-space coords to Unity world-space.
    // All rect/zone x,y in the JSON use image-space: (0,0) = top-left, y grows downward.
    private int _levelHeight;

    // ─── Lifecycle ────────────────────────────────────────────────────────────
    private void Awake()
    {
        // Subscribe in Awake (not Start) — LevelLoader fires OnLevelLoaded at the
        // end of its coroutine, which can complete before Start() on this script runs.
        GameEvents.OnLevelLoaded += Initialize;
    }

    private void Start()
    {
        if (playerTransform == null)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerTransform = player.transform;
            else Debug.LogWarning("[LevelEventProcessor] No GameObject with tag 'Player' found.");
        }
    }

    private void OnDestroy()
    {
        GameEvents.OnLevelLoaded -= Initialize;
    }

    // ─── Initialization ───────────────────────────────────────────────────────
    private void Initialize(LevelData data)
    {
        // Clear any previous level state
        _events.Clear();
        _firedOnce.Clear();
        _actionMap.Clear();
        DestroyZoneColliders();

        if (data.events == null || data.actions == null) return;

        // Store level height for image→Unity coordinate conversion.
        // Image-space: y=0 at top row. Unity tilemap: y=0 at bottom row.
        // Conversion: unityY = levelHeight - 1 - imageY
        _levelHeight = data.layout?.Length ?? 0;

        // Register all events
        foreach (var evt in data.events)
        {
            if (string.IsNullOrEmpty(evt.id)) continue;
            _events[evt.id] = evt;
            _firedOnce[evt.id] = false;
        }

        // Register all actions into the event→actions map
        foreach (var action in data.actions)
        {
            if (string.IsNullOrEmpty(action.@event)) continue;
            if (!_actionMap.ContainsKey(action.@event))
                _actionMap[action.@event] = new List<LevelAction>();
            _actionMap[action.@event].Add(action);
        }

        // Create runtime trigger zones for zone-based events
        foreach (var evt in data.events)
        {
            if (evt.type == "playerEnterZone" && evt.zone != null)
                CreateZoneTrigger(evt);
        }

        Debug.Log($"[LevelEventProcessor] Initialized — {data.events.Length} events, {data.actions.Length} actions. LevelHeight={_levelHeight}");
    }

    // ─── Zone Collider Creation ───────────────────────────────────────────────
    private readonly List<GameObject> _zoneObjects = new();

    private void CreateZoneTrigger(LevelEvent evt)
    {
        LevelRect z = evt.zone;

        var go = new GameObject($"Zone_{evt.id}");
        go.transform.SetParent(transform);
        go.layer = LayerMask.NameToLayer("Default");

        // Zone coords are in image-space (y=0 at top).
        // Convert to Unity world-space center:
        //   unityY of top edge    = levelHeight - 1 - z.y
        //   unityY of bottom edge = levelHeight - 1 - (z.y + z.h - 1)
        //   world center Y = (bottom + top) / 2 * blockSize
        float unityYTop    = (_levelHeight - 1 - z.y) * blockSize + blockSize;       // top world edge
        float unityYBottom = (_levelHeight - 1 - (z.y + z.h - 1)) * blockSize;       // bottom world edge
        float worldX = z.x * blockSize + (z.w * blockSize) / 2f;
        float worldY = (unityYTop + unityYBottom) / 2f;
        go.transform.position = new Vector3(worldX, worldY, 0f);

        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(z.w * blockSize, z.h * blockSize);

        // Attach a detector component that will callback into this processor
        var detector = go.AddComponent<LevelZoneDetector>();
        detector.Setup(evt.id, this);

        _zoneObjects.Add(go);
    }

    private void DestroyZoneColliders()
    {
        foreach (var go in _zoneObjects)
            if (go != null) Destroy(go);
        _zoneObjects.Clear();
    }

    // ─── Event Raising ────────────────────────────────────────────────────────
    /// <summary>Called by LevelZoneDetector when the player enters a zone.</summary>
    public void RaiseEvent(string eventId)
    {
        if (!_events.TryGetValue(eventId, out LevelEvent evt)) return;

        // Respect the "once" flag
        if (evt.once && _firedOnce[eventId]) return;
        if (evt.once) _firedOnce[eventId] = true;

        Debug.Log($"[LevelEventProcessor] Event fired: {eventId}");

        if (!_actionMap.TryGetValue(eventId, out var actions)) return;

        foreach (var action in actions)
            StartCoroutine(LevelActionExecutor.Execute(action, targetTilemap, blockSize, _levelHeight));
    }
}
