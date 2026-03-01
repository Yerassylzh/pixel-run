# Player System

**Files:** `Scripts/Player/PlayerController.cs`

Handles everything the player character does physically. Subscribes to InputManager events and translates them into Rigidbody2D forces.

## What it owns
- Horizontal movement
- Variable-height jumping (short tap = low arc, held = full arc)
- Snappier fall gravity so the character doesn't feel floaty
- Ground detection via collision contact normals (no raycasting)
- Grace timer to prevent animation flicker across tile seams
- Animator state (`running`, `jumping`)
- Sprite flip direction based on movement
- Firing `GameEvents.RaisePlayerDied` and `RaiseLevelComplete`

## What it does NOT own
- Restart logic (lives in a future GameManager)
- Level loading, camera control
- UI overlays (death screen, win screen)

## Physics Config (Rigidbody2D)
| Field | Value |
|-------|-------|
| Mass | 1 |
| Gravity Scale | 5 |
| Collision Detection | Continuous |
| Freeze Rotation Z | ✅ |

Use **Capsule Collider 2D** (not Box) to prevent catching on tile seams.
