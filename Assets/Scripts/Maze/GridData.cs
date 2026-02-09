using System;

/// <summary>
/// Simple grid of cells. This is what every generator returns—same format for all algorithms.
/// </summary>
[Serializable]
public struct GridData
{
    public int Width;
    public int Height;
    public CellType[] Cells;

    public CellType Get(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
            return CellType.Wall;
        return Cells[y * Width + x];
    }

    public void Set(int x, int y, CellType type)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
            return;
        Cells[y * Width + x] = type;
    }

    /// <summary>
    /// Create a new grid with the given size. Cells are not initialized (caller fills them).
    /// </summary>
    public static GridData Create(int width, int height)
    {
        return new GridData
        {
            Width = width,
            Height = height,
            Cells = new CellType[width * height]
        };
    }
}
