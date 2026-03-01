# Level Event System — API Reference

Events and Actions are declared independently in the level JSON. Actions subscribe to an event by referencing its `id`. When an event fires, all subscribed actions execute.

---

## Event Types

### `playerEnterZone`
Fires once (or repeatedly if `"once": false`) when the player's collider enters the defined rectangle.

```json
{
  "id": "string — unique event ID",
  "type": "playerEnterZone",
  "once": true,
  "zone": { "x": 0, "y": 0, "w": 10, "h": 10 }
}
```
| Field | Type | Description |
|-------|------|-------------|
| `zone.x` | int | Left edge of the zone (tile units) |
| `zone.y` | int | Bottom edge of the zone (tile units) |
| `zone.w` | int | Width of the zone |
| `zone.h` | int | Height of the zone |
| `once` | bool | If true, event fires only once and deactivates |

---

## Action Types

### `slideTilesDown`
Smoothly moves all tiles in a rectangle downward at a given speed, then optionally destroys them.

```json
{
  "id": "string — unique action ID",
  "event": "string — event ID to subscribe to",
  "type": "slideTilesDown",
  "rect": { "x": 0, "y": 0, "w": 10, "h": 5 },
  "speed": 4.0,
  "delay": 0.0,
  "thenDestroy": true
}
```
| Field | Type | Description |
|-------|------|-------------|
| `rect` | LevelRect | The tile rectangle to move |
| `speed` | float | Movement speed in world units per second |
| `delay` | float | Seconds to wait before starting |
| `thenDestroy` | bool | If true, removes all tiles after sliding is complete |

---

## Full Level JSON Structure

```json
{
  "levelId": "Level_001",
  "layout": [ ... ],

  "events": [
    {
      "id": "evt_my_event",
      "type": "playerEnterZone",
      "once": true,
      "zone": { "x": 28, "y": 0, "w": 4, "h": 8 }
    }
  ],

  "actions": [
    {
      "id": "act_my_action",
      "event": "evt_my_event",
      "type": "slideTilesDown",
      "rect": { "x": 18, "y": 0, "w": 20, "h": 3 },
      "speed": 4.0,
      "delay": 0.0,
      "thenDestroy": true
    }
  ]
}
```

> [!NOTE]
> Zone trigger colliders are created automatically at runtime from the zone coordinates. They are invisible and have no physics weight — they only detect the player passing through.
