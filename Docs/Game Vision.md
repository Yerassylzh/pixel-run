# Pixel Run — Game Vision

## What It Is
A short, precise, brutally challenging 2D pixel platformer. You guide a pixel character through trap-filled paths to an exit portal. One mistake = instant death + instant restart. Every level is designed to be rage-inducing but fair — the "just one more try" loop.

## Screens
| Screen | Content |
|--------|---------|
| **Menu** | Level select grid — locked/unlocked levels |
| **Game** | Level gameplay — HUD, death, win overlays |

## Platforms
| Platform | Distribution | Input |
|----------|-------------|-------|
| **Yandex Games** | Browser (PC + Mobile) | Keyboard / Touch |
| **Android** | Google Play | Touch |

## Game Feel
- Level width is always **exactly 500 blocks**. Height varies per level.
- Screen always fits the full level width — no black bars, no scrolling.
- Fails and restarts are **instant** — zero delay, zero animation.
- Build size target: **under 8 MB**.

## Block Types
| Color | Type | Behavior |
|-------|------|----------|
| Dark Gray | Solid Wall | Blocks movement |
| Red | Spike | Instant death on touch |
| Cyan | Portal | Level complete |

## Services (per platform)
Each service has one shared interface. The platform implementation is swapped at boot — the rest of the game never knows which platform it's on.

| Service | Purpose |
|---------|---------|
| **Save** | Progress, unlocks, settings |
| **Ads** | Interstitials between levels, rewarded ads |
| **IAP** | Remove ads, future cosmetics |
| **Localization** | Russian + English (minimum) |

## Content Goal
**20+ handcrafted levels** authored as JSON files. No scene editing required to add a level — drop a JSON, it appears in the menu automatically.
