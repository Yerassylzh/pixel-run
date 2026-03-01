using UnityEngine;
using UnityEngine.Tilemaps;


public class LevelLoader : MonoBehaviour
{
    [System.Serializable]
    public struct TileColorMapping
    {
        public string hexColor;
        public TileBase tile;
    }

    public TextAsset jsonLevelFile;
    public Tilemap targetTilemap;
    
    [Header("Tile Mappings")]
    [Tooltip("Map exact hex colors from JSON (e.g. '#FF0000') to specific Tile assets.")]
    public TileColorMapping[] colorMappings;

    [Tooltip("Fallback tile if a color isn't formally mapped (will be dynamically tinted)")]
    public TileBase fallbackTile; 
    
    private System.Collections.Generic.Dictionary<string, TileBase> _tileDict;
    
    [Header("Settings")]
    public float blockSize = 1f;
    public int levelWidth = 500;

    private LevelData _currentLevelData;
    private int _levelHeight;

    private void Start()
    {
        _tileDict = new System.Collections.Generic.Dictionary<string, TileBase>();
        if (colorMappings != null)
        {
            foreach (var mapping in colorMappings)
            {
                string key = mapping.hexColor.ToUpper().Trim();
                if (!string.IsNullOrEmpty(key) && !_tileDict.ContainsKey(key))
                {
                    _tileDict.Add(key, mapping.tile);
                }
            }
        }

        if (jsonLevelFile != null)
        {
            LoadLevel(jsonLevelFile.text);
        }
        else
        {
            Debug.LogWarning("No JSON Level File attached to LevelLoader.");
        }
    }

    public void LoadLevel(string json)
    {
        LevelData data = JsonUtility.FromJson<LevelData>(json);

        if (data == null || data.layout == null)
        {
            Debug.LogError("Failed to parse level data. Make sure JSON format is correct.");
            return;
        }

        _currentLevelData = data;
        _levelHeight = data.layout.Length;

        // Tell the camera the exact level height so it can center itself properly
        WidthFitCamera widthCam = Camera.main?.GetComponent<WidthFitCamera>();
        if (widthCam != null)
        {
            widthCam.levelHeight = _levelHeight * blockSize;
        }
        
        // Start building the level over time so we don't crash the GPU driver!
        StartCoroutine(BuildLevelCoroutine(data));
    }

    private System.Collections.IEnumerator BuildLevelCoroutine(LevelData data)
    {
        int blocksProcessedThisFrame = 0;
        int maxBlocksPerFrame = 5000; // Safe number that won't lag Unity

        for (int y = 0; y < _levelHeight; y++)
        {
            LevelRow row = data.layout[y];
            
            for (int x = 0; x < row.cells.Length && x < levelWidth; x++)
            {
                string hexColor = row.cells[x];
                
                // If the string is empty or transparent, skip it
                if (string.IsNullOrEmpty(hexColor) || 
                   (ColorUtility.TryParseHtmlString(hexColor, out Color parseColor) && parseColor.a <= 0.01f))
                {
                    continue;
                }

                if (ColorUtility.TryParseHtmlString(hexColor, out Color blockColor))
                {
                    Vector3Int tilePos = new Vector3Int(x, _levelHeight - 1 - y, 0);
                    string lookupHex = hexColor.ToUpper().Trim();
                    
                    if (_tileDict != null && _tileDict.TryGetValue(lookupHex, out TileBase mappedTile) && mappedTile != null)
                    {
                        targetTilemap.SetTile(tilePos, mappedTile);
                        targetTilemap.SetTileFlags(tilePos, TileFlags.None);
                        targetTilemap.SetColor(tilePos, Color.white); // Ensure no tint
                    }
                    else if (fallbackTile != null)
                    {
                        targetTilemap.SetTile(tilePos, fallbackTile);
                        targetTilemap.SetTileFlags(tilePos, TileFlags.None); 
                        targetTilemap.SetColor(tilePos, blockColor); // Dynamic tint fallback
                    }

                    blocksProcessedThisFrame++;
                    
                    // If we've hit our limit for this frame, pause and wait for the next frame
                    if (blocksProcessedThisFrame >= maxBlocksPerFrame)
                    {
                        blocksProcessedThisFrame = 0;
                        yield return null; // Pauses execution until next frame
                    }
                }
            }
        }

        // Level fully built — notify all listeners (e.g. LevelEventProcessor, camera)
        GameEvents.RaiseLevelLoaded(_currentLevelData);
        Debug.Log("Level loaded successfully!");
    }
}
