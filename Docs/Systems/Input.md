# Input System

**Files:** `Scripts/Input/InputManager.cs`

A singleton that lives for the entire session. Watches for input from keyboard (PC) and touch screen (mobile), converts them into clean C# events.

## What it owns
- Reading raw input from `Keyboard.current` (PC) and touch screen (mobile)
- Firing events: `OnJumpPressed`, `OnJumpReleased`, `OnMoveInput(float direction)`
- Distinguishing taps (jump) from horizontal swipes (move) on mobile

## What it does NOT own
What happens after input — movement, animation, sound. Those systems subscribe to the events.

## Rules
- Nothing else in the game reads `Input.*` or `Keyboard.current` directly
- Subscribe in `Start()`, unsubscribe in `OnDisable()`
