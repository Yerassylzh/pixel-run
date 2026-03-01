using System;
using UnityEngine;

/// <summary>
/// Pure data models serialized from level JSON files.
/// 
/// LevelRow: one horizontal row of cells in the level grid. Each cell is a hex color string.
/// LevelData: the complete level definition — its ID, background colors, and the full grid.
/// 
/// JsonUtility does not support 2D arrays (string[][]), so each row is wrapped in LevelRow.
/// </summary>

[Serializable]
public class LevelRow
{
    public string[] cells;
}

[Serializable]
public partial class LevelData
{
    public string levelId;
    public string upperFillColor;
    public string bottomFillColor;
    public LevelRow[] layout;
}
