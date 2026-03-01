# Camera System

**Files:** `Scripts/Utils/WidthFitCamera.cs`

Runs every `LateUpdate`. Fits the level width exactly to the screen and centers the camera on the level. Completely static once the level is loaded.

## What it owns
- Calculating orthographic size from screen aspect ratio so level width fills the screen
- Centering the camera horizontally (`desiredWorldWidth / 2`)
- Centering the camera vertically (`levelHeight / 2`) using the value set by LevelLoader

## What it does NOT own
- Following the player
- Camera transitions or shake effects

## How it works
```
orthographicSize = desiredWorldWidth / (2 * aspectRatio)
camera.x = desiredWorldWidth / 2
camera.y = levelHeight / 2   ← set by LevelLoader at runtime
```
This guarantees the full 500-block width is always visible at any screen resolution.
