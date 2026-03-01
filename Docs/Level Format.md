# Level Data Protocol

To accommodate a massive variety of colors and block types without relying on confusing numerical IDs or hardcoded indices, we will use a **Legend-Based JSON Structure**.

This allows you to visually map out your levels using ASCII characters (`#`, `A`, `^`, etc.) inside an array of strings, while explicitly defining what those characters do (their gameplay type and their hex color) at the top of the same file.

## Features of this Protocol

1. **Unity Built-in Sprites:** All blocks use the default Unity square sprite (no external textures).
2. **Vertical Padding Integration:** Explicitly specifies colors for the blocks that will infinitely fill the empty top and bottom space on tall mobile screens.
3. **Character-to-Data Mapping:** Avoids numbering sections by using recognizable characters mapped to specific configurations.

## Example JSON Structure

```json
{
  "levelId": "Level_001",
  "levelName": "The Beginning",
  
  "padding": {
    "upperFillColor": "#111111",
    "bottomFillColor": "#222222"
  },

  "legend": {
    "#": { "type": "Solid", "color": "#5A5A5A" },
    "1": { "type": "Solid", "color": "#880000" },
    "2": { "type": "Solid", "color": "#008800" },
    "^": { "type": "Spike", "color": "#FF2222" },
    "C": { "type": "Crumble", "color": "#C68C53" },
    "P": { "type": "Portal", "color": "#00DDFF" },
    ".": { "type": "Empty", "color": "#00000000" } 
  },

  "layout": [
    "########################################",
    "#......................................#",
    "#.......1122...........................#",
    "#....................^.................#",
    "#......C......########.................#",
    "#..............................P.......#",
    "########################################"
  ]
}
```

## How It Works in Unity

1. **Parsing:** The C# JSON parser reads the `legend` dictionary first.
2. **Generation:** It loops through every character in the `layout` array.
3. **Instantiation:** For each character, it looks up the corresponding `type` in the legend, spawns the correct prefab logic (e.g., Spike vs Solid), assigns Unity's builtin square sprite, and tints the `SpriteRenderer` exactly to the `color` specified.
4. **Padding:** The script calculates leftover vertical screen space based on the camera aspect ratio and continues instantiating solid blocks formatted with `upperFillColor` and `bottomFillColor` in the excess space above and below the grid.
