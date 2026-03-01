# Core Architecture

**Files:** `Scripts/Core/`

Three files that form the backbone for cross-platform support.

---

## Services — `Services.cs`
A static registry. Register a concrete implementation once, retrieve it anywhere by interface.

```csharp
Services.Register<IAdService>(new YandexAdService());
Services.Get<IAdService>().ShowInterstitial();
```

**Rule:** Never reference a concrete platform class outside of `PlatformBootstrapper.cs`.

---

## GameEvents — `GameEvents.cs`
A static event bus for decoupled communication between systems.

| Event | Fired by | Listened by |
|-------|----------|-------------|
| `OnLevelLoaded(LevelData)` | LevelLoader | Camera, GameManager |
| `OnPlayerDied(Vector2)` | PlayerController | GameManager, UI |
| `OnLevelComplete(string)` | PlayerController | GameManager, Ads, UI |

**Rule:** Systems never reference each other's MonoBehaviour directly — use events.

---

## PlatformBootstrapper — `PlatformBootstrapper.cs`
Runs first (Script Execution Order = **-100**). Detects platform and registers services.

```
UNITY_WEBGL  → Yandex SDK implementations
UNITY_ANDROID → AdMob / Google Play implementations
Editor       → Stub/mock implementations for testing
```

**Rule:** This is the only file that knows which platform is active.

---

## Service Interfaces — `Scripts/Core/Services/`
| Interface | Responsibility |
|-----------|---------------|
| `IAdService` | Show interstitials and rewarded ads |
| `ISaveService` | Save and load progress / settings |
| `IIAPService` | Purchases and restore |
| `ILocalizationService` | Translated strings by key |
