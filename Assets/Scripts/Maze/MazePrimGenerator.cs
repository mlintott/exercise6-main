using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// This algorithm starts with a single small room in a field of solid rock. Then, over and
// over, it looks at the edge of the carved area, randomly picks one wall
// to knock down, and turns the space behind it into a new room. Repeating this
// "grow outward by knocking down edge walls" process gradually carves a maze
// that covers the whole area.
public class MazePrimGenerator : MonoBehaviour, IGenerator
{
    /// This enum represents the cardinal directions used when expanding the maze.
    /// The underlying integer values (0..3) are used as indices into StepX/StepY.
    private enum Direction
    {
        North = 0,
        East = 1,
        South = 2,
        West = 3
    }

    /// This array represents the x-coordinates of the steps we take when moving in each direction.
    private static readonly int[] StepX = { 0, 2, 0, -2 };
    private static readonly int[] StepY = { 2, 0, -2, 0 };

    /// This function ensures the maze dimension is an odd number and at least 5.
    /// Prim's algorithm, like DFS, assumes we carve cells at odd indices (1, 3, 5, ...).
    private static int MakeOddAtLeastFive(int value)
    {
        return Mathf.Max(5, (value / 2) * 2 + 1);
    }

    /// This function fills every cell in the grid with walls.
    /// This sets up a solid grid before we start carving passages.
    private static void FillWithWalls(GridData data)
    {
        for (int i = 0; i < data.Cells.Length; i++)
        {
            data.Cells[i] = CellType.Wall;
        }
    }

    public GridData Generate(int seed, int width, int height)
    {
        // Step 1: Normalize requested maze size to odd dimensions.
        width = MakeOddAtLeastFive(width);
        height = MakeOddAtLeastFive(height);

        GridData data = GridData.Create(width, height);
        
        // Step 2: Fill the grid with walls.
        FillWithWalls(data);

        // Step 3: Initialize the random number generator.
        System.Random rng = new System.Random(seed);

        // Start the maze at (1, 1).
        data.Set(1, 1, CellType.Floor);
        var frontier = new List<(int x, int y)>();
        AddFrontier(data, 1, 1, frontier);

        while (frontier.Count > 0)
        {
            int idx = rng.Next(frontier.Count);
            (int fx, int fy) = frontier[idx];
            frontier.RemoveAt(idx);

            if (data.Get(fx, fy) == CellType.Floor)
                continue; // already carved

            // Neighbors at distance 2 that are already part of the maze (floor).
            var floorNeighbors = new List<int>();
            for (int d = 0; d < 4; d++)
            {
                int nx = fx + StepX[d];
                int ny = fy + StepY[d];
                if (nx > 0 && nx < width - 1 && ny > 0 && ny < height - 1 && data.Get(nx, ny) == CellType.Floor)
                    floorNeighbors.Add(d);
            }

            if (floorNeighbors.Count == 0)
                continue;

            int dirIndex = floorNeighbors[rng.Next(floorNeighbors.Count)];
            Direction dir = (Direction)dirIndex;

            // Carve the wall between the frontier cell and the chosen neighbor,
            // then add the frontier cell itself to the maze.
            int midX = fx + StepX[(int)dir] / 2;
            int midY = fy + StepY[(int)dir] / 2;
            data.Set(midX, midY, CellType.Floor);
            data.Set(fx, fy, CellType.Floor);

            AddFrontier(data, fx, fy, frontier);
        }

        return data;
    }

    /// Add wall cells at distance 2 from (x, y) that are still walls to the frontier (no duplicates).
    /// These are candidate cells that could be connected to the maze next.
    private static void AddFrontier(GridData data, int x, int y, List<(int x, int y)> frontier)
    {
        for (int d = 0; d < 4; d++)
        {
            int nx = x + StepX[d];
            int ny = y + StepY[d];
            if (nx <= 0 || nx >= data.Width - 1 || ny <= 0 || ny >= data.Height - 1)
                continue;
            if (data.Get(nx, ny) == CellType.Wall)
                frontier.Add((nx, ny));
        }
    }

    /// Same algorithm as Generate but yields after each carve for visualization.
    public IEnumerator GenerateAnimated(int seed, int width, int height)
    {
        // Normalize requested maze size to odd dimensions.
        width = MakeOddAtLeastFive(width);
        height = MakeOddAtLeastFive(height);

        GridData data = GridData.Create(width, height);
        FillWithWalls(data);

        System.Random rng = new System.Random(seed);

        // Start the maze at (1, 1).
        data.Set(1, 1, CellType.Floor);
        yield return data;

        var frontier = new List<(int x, int y)>();
        AddFrontier(data, 1, 1, frontier);

        while (frontier.Count > 0)
        {
            int idx = rng.Next(frontier.Count);
            (int fx, int fy) = frontier[idx];
            frontier.RemoveAt(idx);

            if (data.Get(fx, fy) == CellType.Floor)
                continue;

            var floorNeighbors = new List<int>();
            for (int d = 0; d < 4; d++)
            {
                int nx = fx + StepX[d];
                int ny = fy + StepY[d];
                if (nx > 0 && nx < width - 1 && ny > 0 && ny < height - 1 && data.Get(nx, ny) == CellType.Floor)
                    floorNeighbors.Add(d);
            }

            if (floorNeighbors.Count == 0)
                continue;

            int dirIndex = floorNeighbors[rng.Next(floorNeighbors.Count)];
            Direction dir = (Direction)dirIndex;
            int midX = fx + StepX[(int)dir] / 2;
            int midY = fy + StepY[(int)dir] / 2;
            data.Set(midX, midY, CellType.Floor);
            data.Set(fx, fy, CellType.Floor);
            yield return data;

            AddFrontier(data, fx, fy, frontier);
        }
    }
}
