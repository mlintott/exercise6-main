using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Generates cave-like maps using cellular automata: start with random noise,
/// then smooth it over a few iterations. Produces organic blobs—different feel from the DFS maze.
/// </summary>
public class CellularCavesGenerator : MonoBehaviour, IGenerator
{
    [Tooltip("Probability (0-1) that a cell starts as floor. ~0.45 gives nice caves.")]
    [Range(0.3f, 0.6f)]
    public float FillProbability = 0.45f;

    [Tooltip("Number of smoothing passes. More = smoother, fewer small holes.")]
    [Range(2, 6)]
    public int Iterations = 4;

    [Tooltip("If this many or more of the 8 neighbors are walls, this cell becomes wall.")]
    [Range(4, 6)]
    public int WallThreshold = 5;

    public GridData Generate(int seed, int width, int height)
    {
        width = Mathf.Max(3, width);
        height = Mathf.Max(3, height);

        GridData data = GridData.Create(width, height);
        System.Random rng = new System.Random(seed);

        // Step 1: Fill randomly (border stays wall—we only randomize interior)
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (IsBorder(x, y, width, height))
                    data.Set(x, y, CellType.Wall);
                else
                    data.Set(x, y, rng.NextDouble() < FillProbability ? CellType.Floor : CellType.Wall);
            }
        }

        // Step 2: Smooth over several iterations (count 8 neighbors, apply rule)
        for (int iter = 0; iter < Iterations; iter++)
        {
            GridData next = GridData.Create(width, height);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (IsBorder(x, y, width, height))
                    {
                        next.Set(x, y, CellType.Wall);
                        continue;
                    }
                    int wallCount = Count8NeighborWalls(data, x, y);
                    next.Set(x, y, wallCount >= WallThreshold ? CellType.Wall : CellType.Floor);
                }
            }
            data = next;
        }

        return data;
    }

    /// <summary>
    /// Same as Generate but yields after initial fill and after each smoothing iteration for visualization.
    /// </summary>
    public IEnumerator GenerateAnimated(int seed, int width, int height)
    {
        width = Mathf.Max(3, width);
        height = Mathf.Max(3, height);

        GridData data = GridData.Create(width, height);
        System.Random rng = new System.Random(seed);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (IsBorder(x, y, width, height))
                    data.Set(x, y, CellType.Wall);
                else
                    data.Set(x, y, rng.NextDouble() < FillProbability ? CellType.Floor : CellType.Wall);
            }
        }
        yield return data;

        for (int iter = 0; iter < Iterations; iter++)
        {
            GridData next = GridData.Create(width, height);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (IsBorder(x, y, width, height))
                    {
                        next.Set(x, y, CellType.Wall);
                        continue;
                    }
                    int wallCount = Count8NeighborWalls(data, x, y);
                    next.Set(x, y, wallCount >= WallThreshold ? CellType.Wall : CellType.Floor);
                }
            }
            data = next;
            yield return data;
        }
    }

    private static bool IsBorder(int x, int y, int width, int height)
    {
        return x == 0 || x == width - 1 || y == 0 || y == height - 1;
    }

    private static int Count8NeighborWalls(GridData data, int x, int y)
    {
        int count = 0;
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
                if (dx != 0 || dy != 0)
                    if (data.Get(x + dx, y + dy) == CellType.Wall)
                        count++;
        return count;
    }
}
