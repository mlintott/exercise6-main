using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Paints a GridData onto a Unity Tilemap. Assign the Tilemap and wall/floor tiles in the Inspector.
/// </summary>
public class TilemapMazeRenderer : MonoBehaviour
{
    public Tilemap Tilemap;
    public TileBase WallTile;
    public TileBase FloorTile;
    public TileBase GoalTile;

    /// <summary>
    /// Clear the tilemap and paint the grid: Wall cells get WallTile, Floor cells get FloorTile, Goal cells get GoalTile.
    /// </summary>
    public void Render(GridData data)
    {
        if (Tilemap == null || data.Cells == null)
            return;

        Tilemap.ClearAllTiles();

        for (int y = 0; y < data.Height; y++)
        {
            for (int x = 0; x < data.Width; x++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                CellType cell = data.Get(x, y);
                TileBase tile = cell == CellType.Wall ? WallTile
                    : cell == CellType.Goal && GoalTile != null ? GoalTile
                    : FloorTile;
                Tilemap.SetTile(pos, tile);
            }
        }
    }
}
