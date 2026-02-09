using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// This algorithm generates a cave-like maze using a simple cellular automaton.
// First it fills the grid with random walls and open spaces. Then it runs
// several rounds where each cell looks at its 8 neighbors:
//   - if many neighbors are walls, this cell becomes a wall,
//   - if few neighbors are walls, this cell becomes an open floor.
// These smoothing steps turn noisy randomness into cave-shaped rooms and tunnels,
// and finally we clean up the map so all open tiles are connected and there is
// always a path from the start to the goal.
public class MazeCAGenerator : MonoBehaviour, IGenerator
{
    [Range(0.1f, 0.9f)]
    public float InitialWallChance = 0.45f;
    [Range(1, 10)]
    public int SmoothingIterations = 5;
    [Range(1, 7)]
    public int WallThreshold = 4;

    /// This function ensures the maze dimension is an odd number and at least 11.
    /// Cellular automata work best on an odd-sized grid with a solid border.
    private static int MakeOddAtLeastEleven(int value)
    {
        return Mathf.Max(11, (value / 2) * 2 + 1);
    }

    public GridData Generate(int seed, int width, int height)
    {
        // Step 1: Normalize requested maze size to an odd value with a minimum of 11.
        width = MakeOddAtLeastEleven(width);
        height = MakeOddAtLeastEleven(height);

        // Step 2: Create the grid data.
        GridData data = GridData.Create(width, height);
       
        // Step 3: Initialize the random number generator.
        System.Random rng = new System.Random(seed);

        // Step 4: Fill the grid with noise.
        FillWithNoise(data, rng);

        // Step 5: Perform several smoothing passes.
        for (int i = 0; i < SmoothingIterations; i++)
            data = SmoothStep(data);

        // Step 6: Ensure the cave is one connected region and that there is a path from start to goal.
        EnsureConnectivity(data, rng);
        return data;
    }

    public IEnumerator GenerateAnimated(int seed, int width, int height)
    {
        // Step 1: Normalize requested maze size to an odd value with a minimum of 11.
        width = MakeOddAtLeastEleven(width);
        height = MakeOddAtLeastEleven(height);

        // Step 2: Create the grid data.
        GridData data = GridData.Create(width, height);

        // Step 3: Initialize the random number generator.
        System.Random rng = new System.Random(seed);

        // Step 4: Fill the grid with noise.
        FillWithNoise(data, rng);
        yield return data;

        // Step 5: Perform several smoothing passes.
        for (int i = 0; i < SmoothingIterations; i++)
        {
            data = SmoothStep(data);
            yield return data;
        }

        // Step 6: Ensure the cave is one connected region and that there is a path from start to goal.
        EnsureConnectivity(data, rng);
        yield return data;
    }

    /// This function fills the grid with random walls/floors, keeping a solid outer border.
    /// Each interior cell becomes a wall with probability InitialWallChance.
    private void FillWithNoise(GridData data, System.Random rng)
    {
        for (int y = 0; y < data.Height; y++)
        {
            for (int x = 0; x < data.Width; x++)
            {
                if (IsBorder(data, x, y))
                {
                    data.Set(x, y, CellType.Wall);
                    continue;
                }

                bool isWall = rng.NextDouble() < InitialWallChance;
                data.Set(x, y, isWall ? CellType.Wall : CellType.Floor);
            }
        }
        ForceStartAndGoalOpen(data);
    }

    /// This function performs one smoothing step of the cellular automaton.
    /// For each cell, we look at its 8 neighbors and decide whether this cell
    /// should be wall or floor based on WallThreshold.
    private GridData SmoothStep(GridData data)
    {
        GridData next = GridData.Create(data.Width, data.Height);
        for (int y = 0; y < data.Height; y++)
        {
            for (int x = 0; x < data.Width; x++)
            {
                if (IsBorder(data, x, y))
                {
                    next.Set(x, y, CellType.Wall);
                    continue;
                }

                int wallCount = CountAdjacentWalls(data, x, y);
                if (wallCount > WallThreshold)
                    next.Set(x, y, CellType.Wall);
                else if (wallCount < WallThreshold)
                    next.Set(x, y, CellType.Floor);
                else
                    next.Set(x, y, data.Get(x, y));
            }
        }
        ForceStartAndGoalOpen(next);
        return next;
    }

    /// This function counts how many of the 8 neighboring cells (in a 3x3 square around (x, y))
    /// are walls. The center cell itself is not included in the count.
    private static int CountAdjacentWalls(GridData data, int x, int y)
    {
        int count = 0;
        for (int dy = -1; dy <= 1; dy++)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                if (dx == 0 && dy == 0)
                    continue;
                if (data.Get(x + dx, y + dy) == CellType.Wall)
                    count++;
            }
        }
        return count;
    }

    /// This function ensures the cave is one connected region and that start and goal are connected.
    /// 1. Make sure start and goal are open.
    /// 2. If goal is not reachable, carve a simple tunnel between start and goal.
    /// 3. Remove any floor tiles that are in disconnected pockets.
    /// 4. Re-open start and goal (in case they were changed).
    private void EnsureConnectivity(GridData data, System.Random rng)
    {
        Vector2Int start = new Vector2Int(1, 1);
        Vector2Int goal = new Vector2Int(data.Width - 2, data.Height - 2);

        data.Set(start.x, start.y, CellType.Floor);
        data.Set(goal.x, goal.y, CellType.Floor);

        bool[] reachable = FloodFill(data, start);
        if (!reachable[goal.y * data.Width + goal.x])
            CarveTunnel(data, rng, start, goal);

        reachable = FloodFill(data, start);
        for (int y = 0; y < data.Height; y++)
        {
            for (int x = 0; x < data.Width; x++)
            {
                int idx = y * data.Width + x;
                if (data.Get(x, y) == CellType.Floor && !reachable[idx])
                    data.Set(x, y, CellType.Wall);
            }
        }

        data.Set(start.x, start.y, CellType.Floor);
        data.Set(goal.x, goal.y, CellType.Floor);
    }

    /// This function performs a breadth-first search (BFS) flood fill from the start position.
    /// Returns an array where reachable[i] is true if cell i can be reached
    /// from start by walking only on floor tiles.
    private static bool[] FloodFill(GridData data, Vector2Int start)
    {
        bool[] visited = new bool[data.Cells.Length];
        if (data.Get(start.x, start.y) == CellType.Wall)
            return visited;

        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        queue.Enqueue(start);
        visited[start.y * data.Width + start.x] = true;

        int[] dx = { 1, -1, 0, 0 };
        int[] dy = { 0, 0, 1, -1 };

        while (queue.Count > 0)
        {
            Vector2Int p = queue.Dequeue();
            for (int i = 0; i < 4; i++)
            {
                int nx = p.x + dx[i];
                int ny = p.y + dy[i];
                if (nx < 0 || ny < 0 || nx >= data.Width || ny >= data.Height)
                    continue;
                int idx = ny * data.Width + nx;
                if (visited[idx])
                    continue;
                if (data.Get(nx, ny) == CellType.Wall)
                    continue;
                visited[idx] = true;
                queue.Enqueue(new Vector2Int(nx, ny));
            }
        }
        return visited;
    }

    /// This function carves a simple random-walk tunnel from start to goal.
    /// Carves a simple random-walk tunnel from start to goal.
    /// At each step we move one tile closer horizontally or vertically,
    /// randomly choosing between x and y when both are possible.
    private static void CarveTunnel(GridData data, System.Random rng, Vector2Int start, Vector2Int goal)
    {
        int x = start.x;
        int y = start.y;
        data.Set(x, y, CellType.Floor);

        while (x != goal.x || y != goal.y)
        {
            bool moveX;
            if (x != goal.x && y != goal.y)
                moveX = rng.Next(2) == 0;
            else
                moveX = x != goal.x;

            if (moveX)
                x += Math.Sign(goal.x - x);
            else
                y += Math.Sign(goal.y - y);

            data.Set(x, y, CellType.Floor);
        }
    }

    /// This function returns true if (x, y) is on the outer border of the grid.
    /// Returns true if (x, y) is on the outer border of the grid.
    /// We keep the border as solid walls.
    private static bool IsBorder(GridData data, int x, int y)
    {
        return x == 0 || y == 0 || x == data.Width - 1 || y == data.Height - 1;
    }

    /// This function makes sure the start (1,1) and goal (Width-2, Height-2) cells are open.
    /// Makes sure the start (1,1) and goal (Width-2, Height-2) cells are open.
    /// This is applied after noise and smoothing so that we never accidentally
    /// block off the entry or exit of the cave.
    private static void ForceStartAndGoalOpen(GridData data)
    {
        data.Set(1, 1, CellType.Floor);
        data.Set(data.Width - 2, data.Height - 2, CellType.Floor);
    }
}
