using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Executes individual level actions on a Tilemap.
/// Each public method handles one action type and runs as a Coroutine.
///
/// How to use:
///   StartCoroutine(LevelActionExecutor.Execute(action, tilemap, blockSize));
/// </summary>
public static class LevelActionExecutor
{
    /// <summary>
    /// Routes an action to its concrete implementation.
    /// Returns a coroutine handle so the caller can yield on it if needed.
    /// </summary>
    /// <param name="levelHeight">Total rows in the level — used to convert image-space coords to Unity tilemap coords.</param>
    public static IEnumerator Execute(LevelAction action, Tilemap tilemap, float blockSize, int levelHeight)
    {
        if (action.delay > 0f)
            yield return new WaitForSeconds(action.delay);

        switch (action.type)
        {
            case "slideTilesDown":
                yield return SlideTilesDown(action, tilemap, blockSize, levelHeight);
                break;

            default:
                Debug.LogWarning($"[LevelActionExecutor] Unknown action type: '{action.type}'");
                break;
        }
    }

    // ─── slideTilesDown ───────────────────────────────────────────────────────
    // All rect coords use IMAGE-SPACE (x=col from left, y=row from top).
    // Internally converts to Unity tilemap coords before accessing tiles.
    private static IEnumerator SlideTilesDown(LevelAction action, Tilemap tilemap, float blockSize, int levelHeight)
    {
        if (action.rect == null)
        {
            Debug.LogError("[LevelActionExecutor] slideTilesDown: rect is null.");
            yield break;
        }

        LevelRect r = action.rect;

        // Convert image-space rect to Unity tilemap y range.
        // Image row r.y (top of rect in image)    → Unity y = levelHeight - 1 - r.y      (highest Unity y)
        // Image row r.y + r.h - 1 (bottom of rect) → Unity y = levelHeight - r.y - r.h   (lowest Unity y)
        int unityYMax = levelHeight - 1 - r.y;
        int unityYMin = levelHeight - r.y - r.h;

        // Collect tile world positions and colors before clearing the Tilemap
        var tileObjects = new List<GameObject>();

        for (int row = unityYMin; row <= unityYMax; row++)
        {
            for (int col = r.x; col < r.x + r.w; col++)
            {
                Vector3Int cell = new Vector3Int(col, row, 0);
                TileBase tile = tilemap.GetTile(cell);
                if (tile == null) continue;

                Color tileColor = tilemap.GetColor(cell);
                Vector3 worldPos = tilemap.CellToWorld(cell) + new Vector3(blockSize * 0.5f, blockSize * 0.5f, 0);

                // Create a substitute SpriteRenderer quad to represent this tile visually
                GameObject proxy = CreateTileProxy(worldPos, tileColor, blockSize);
                tileObjects.Add(proxy);

                // Remove from Tilemap immediately — the proxy takes over visually
                tilemap.SetTile(cell, null);
            }
        }

        if (tileObjects.Count == 0) yield break;

        // Slide all proxies downward
        float slideSpeed = action.speed > 0 ? action.speed : 4f;
        float slideDistance = r.h * blockSize + 20f; // slide past the level bottom
        float moved = 0f;

        while (moved < slideDistance)
        {
            float delta = slideSpeed * Time.deltaTime;
            foreach (var go in tileObjects)
            {
                if (go != null)
                    go.transform.position += Vector3.down * delta;
            }
            moved += delta;
            yield return null;
        }

        // Destroy proxies
        if (action.thenDestroy)
        {
            foreach (var go in tileObjects)
                if (go != null)
                    Object.Destroy(go);
        }
    }

    // ─── Helpers ──────────────────────────────────────────────────────────────
    private static GameObject CreateTileProxy(Vector3 position, Color color, float size)
    {
        // Reuse a 1x1 white texture to represent the tile as a SpriteRenderer
        var go = new GameObject("TileProxy");
        go.transform.position = position;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = GetWhiteSprite();
        sr.color  = color;
        sr.sortingOrder = 0;

        go.transform.localScale = new Vector3(size, size, 1f);
        return go;
    }

    private static Sprite _whiteSprite;
    private static Sprite GetWhiteSprite()
    {
        if (_whiteSprite != null) return _whiteSprite;

        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        _whiteSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        return _whiteSprite;
    }
}
