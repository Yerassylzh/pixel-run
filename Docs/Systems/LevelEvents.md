# Level Event System

**Files:** `Scripts/Level/LevelEventProcessor.cs` · `LevelZoneDetector.cs` · `LevelActionExecutor.cs` · `LevelEventData.cs`

Reads `events` and `actions` arrays from the level JSON and executes them at runtime without any per-frame polling.

---

## How it works

1. When a level loads, `LevelEventProcessor` reads all events and registers all actions
2. For each zone-based event, an invisible `BoxCollider2D` is created at the zone coordinates
3. When the player enters that collider, Unity fires `OnTriggerEnter2D` → event raises
4. All actions subscribed to that event ID run as coroutines

**No scanning. Unity's physics does the detection for free.**

---

## Components

### `LevelEventProcessor`
The brain. Initializes on `GameEvents.OnLevelLoaded`. Creates zone colliders, holds the event→action map, raises events when zones are entered.

### `LevelZoneDetector`
Sits on each invisible zone collider. When the Player tag enters, calls `RaiseEvent(id)` on the processor. Intentionally dumb — all logic is in the processor.

### `LevelActionExecutor`
Static helper that performs the actual tile operations as coroutines. One method per action type.

**Supported actions:**
| Action | What it does |
|--------|-------------|
| `slideTilesDown` | Copies tiles in a rect to visual proxy objects, smoothly moves them downward, then destroys them |

*More action types added here as they're implemented.*

### `LevelEventData`
Pure data models mirroring the JSON: `LevelEvent`, `LevelAction`, `LevelRect`. Extends `LevelData` via `partial class`.

---

## Rules
- Each action subscribes to exactly one event by ID
- One event can have multiple actions subscribed
- `"once": true` on an event means it fires only once ever
- Zone colliders are recreated fresh on every level load
- Full JSON format → see `Docs/Level Events API.md`
