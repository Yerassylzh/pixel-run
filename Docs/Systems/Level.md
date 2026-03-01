# Level System

**Files:** `Scripts/Level/LevelLoader.cs` · `LevelData.cs`
**Related:** [Level Event System](LevelEvents.md) · [Level Events API](../Level%20Events%20API.md)

Parses JSON level files and populates the foreground Tilemap. Fires `GameEvents.OnLevelLoaded` when the build is complete — the event system and camera both subscribe to this.

## What it owns
- Deserialising JSON into `LevelData` / `LevelRow` models
- Placing tiles on the foreground Tilemap via coroutine (5000 tiles/frame — prevents GPU freeze)
- Color → Tile mapping: Inspector dictionary first, fallback tile with runtime tint second
- Notifying `WidthFitCamera` of the level height after load

## What it does NOT own
- Background Tilemaps (set up in the Unity scene directly)
- Player spawn position
- Camera math

## Data Format
`LevelData` mirrors the JSON exactly:
```
levelId, upperFillColor, bottomFillColor, layout[][]
```
Each cell in `layout` is a hex color string (e.g. `#5A5A5A`) or empty for air.

## Rules
- `LevelData` and `LevelRow` are pure data — no MonoBehaviour dependency
- `JsonUtility` doesn't support `string[][]`, so rows are wrapped in `LevelRow`
