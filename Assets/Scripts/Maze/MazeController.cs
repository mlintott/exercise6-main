using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Single entry point for maze generation: holds the renderer and list of generators,
/// and regenerates when asked (e.g. from a UI Button). Assign references in the Inspector.
/// </summary>
public class MazeController : MonoBehaviour
{
    [Header("Rendering")]
    public TilemapMazeRenderer TilemapMazeRenderer;

    [Header("Camera (optional)")]
    [Tooltip("If set, camera is centered on the maze and zoomed to fit after each regenerate. Leave empty to use Main Camera.")]
    public Camera CameraToCenter;
    [Tooltip("Fraction of screen width used for the maze view (left side). Should match Control Panel layout; 0.75 = panel on right 25%.")]
    [Range(0.5f, 1f)]
    public float MazeViewWidthFraction = 0.75f;

    [Header("Generators (assign all, then pick which to use)")]
    public MonoBehaviour Generator1;
    public MonoBehaviour Generator2;
    public MonoBehaviour Generator3;

    [Header("Settings")]
    public int Width = 32;
    public int Height = 32;
    public int Seed = 12345;
    public bool UseRandomSeed = true;

    [Header("Algorithm choice: 0 = first generator, 1 = second, 2 = third")]
    [Range(0, 2)]
    public int AlgorithmIndex = 0;

    [Header("Visualization")]
    [Tooltip("When enabled, the maze is drawn step-by-step so you can watch the algorithm run.")]
    public bool Animate = true;
    [Tooltip("Seconds to wait after each step when Animate is enabled. Lower = faster.")]
    [Range(0.01f, 0.5f)]
    public float StepDelay = 0.01f;

    [Header("Events")]
    [Tooltip("Invoked after the maze is generated and rendered (including after Reset). Use to reposition the player or hide win UI.")]
    public UnityEvent OnMazeRegenerated;

    private Coroutine _animateRoutine;
    private GridData _currentData;

    private void Start()
    {
        Regenerate();
    }

    /// <summary>
    /// Generate a new maze with the current settings and paint it. Call this from a UI Button.
    /// </summary>
    public void Regenerate()
    {
        if (TilemapMazeRenderer == null)
            return;

        if (UseRandomSeed)
            Seed = Random.Range(0, int.MaxValue);

        IGenerator generator = GetCurrentGenerator();
        if (generator == null)
        {
            Debug.LogError("MazeController: No valid generator assigned. Assign Generator 1 and/or Generator 2 in the Inspector, or use Maze > Setup Maze Scene.");
            return;
        }

        if (Animate)
        {
            if (_animateRoutine != null)
                StopCoroutine(_animateRoutine);
            _animateRoutine = StartCoroutine(RegenerateAnimatedRoutine());
        }
        else
        {
            GridData data = generator.Generate(Seed, Width, Height);
            SetGoalAndStore(data);
            TilemapMazeRenderer.Render(data);
            CenterCameraOnMaze(data.Width, data.Height);
            OnMazeRegenerated?.Invoke();
        }
    }

    private IEnumerator RegenerateAnimatedRoutine()
    {
        IGenerator generator = GetCurrentGenerator();
        if (generator == null)
        {
            Debug.LogError("MazeController: No valid generator assigned. Assign Generator 1 and/or Generator 2 in the Inspector, or use Maze > Setup Maze Scene.");
            yield break;
        }

        // Clear tilemap and center camera so the first frame is visible before steps run.
        // Use the same dimensions the generators will produce (odd grid) so the maze stays centered during animation.
        int effectiveW = EffectiveMazeSize(Width);
        int effectiveH = EffectiveMazeSize(Height);
        if (TilemapMazeRenderer != null && TilemapMazeRenderer.Tilemap != null)
            TilemapMazeRenderer.Tilemap.ClearAllTiles();
        CenterCameraOnMaze(effectiveW, effectiveH);
        yield return null; // let Unity draw the cleared frame

        GridData lastData = default;
        IEnumerator e = generator.GenerateAnimated(Seed, Width, Height);
        while (e.MoveNext())
        {
            object current = e.Current;
            if (current != null && current is GridData)
            {
                lastData = (GridData)current;
                TilemapMazeRenderer.Render(lastData);
                yield return null; // force this frame to render before waiting
                yield return new WaitForSeconds(StepDelay);
            }
        }

        SetGoalAndStore(lastData);
        if (TilemapMazeRenderer != null && lastData.Cells != null)
            TilemapMazeRenderer.Render(lastData);
        CenterCameraOnMaze(lastData.Width, lastData.Height);
        OnMazeRegenerated?.Invoke();
        _animateRoutine = null;
    }

    private void SetGoalAndStore(GridData data)
    {
        if (data.Cells == null)
            return;
        int gx = data.Width - 2;
        int gy = data.Height - 2;
        if (gx >= 0 && gy >= 0)
            data.Set(gx, gy, CellType.Goal);
        _currentData = data;
    }

    /// <summary>
    /// Grid position where the player starts (always walkable in generated mazes).
    /// </summary>
    public Vector2Int GetStartPosition()
    {
        return new Vector2Int(1, 1);
    }

    /// <summary>
    /// Grid position of the goal cell (different texture; reaching it triggers win).
    /// </summary>
    public Vector2Int GetGoalPosition()
    {
        if (_currentData.Cells == null)
            return new Vector2Int(0, 0);
        return new Vector2Int(_currentData.Width - 2, _currentData.Height - 2);
    }

    /// <summary>
    /// True if the cell is Floor or Goal (player can move there).
    /// </summary>
    public bool IsWalkable(int x, int y)
    {
        if (_currentData.Cells == null)
            return false;
        CellType t = _currentData.Get(x, y);
        return t == CellType.Floor || t == CellType.Goal;
    }

    /// <summary>
    /// Same odd-size conversion as the generators use (e.g. 32 -> 33). Min 11 to cover all algorithms.
    /// </summary>
    private static int EffectiveMazeSize(int requestedSize)
    {
        return Mathf.Max(11, (requestedSize / 2) * 2 + 1);
    }

    /// <summary>
    /// Move the camera to the center of the maze and set orthographic size so the whole maze fits.
    /// </summary>
    private void CenterCameraOnMaze(int width, int height)
    {
        Camera cam = CameraToCenter != null ? CameraToCenter : Camera.main;
        if (cam == null || !cam.orthographic)
            return;

        // Restrict camera to the maze view area (left of UI panel) so the maze never draws under the controls
        cam.rect = new Rect(0f, 0f, MazeViewWidthFraction, 1f);

        // Center of maze in world space (grid cells are 1 unit, center at half-integers)
        float centerX = width / 2f;
        float centerY = height / 2f;
        cam.transform.position = new Vector3(centerX, centerY, cam.transform.position.z);

        // Orthographic size so the whole maze fits in the maze view area with a little padding
        float padding = 1f;
        float viewWidth = MazeViewWidthFraction * Screen.width;
        float aspect = viewWidth / Screen.height;
        float sizeForHeight = (height / 2f) + padding;
        float sizeForWidth = (width / 2f) / aspect + padding;
        cam.orthographicSize = Mathf.Max(sizeForHeight, sizeForWidth);
    }

    /// <summary>
    /// Set which algorithm to use (0, 1, or 2). Call from a UI Dropdown if you add one.
    /// </summary>
    public void SetAlgorithmIndex(int index)
    {
        AlgorithmIndex = Mathf.Clamp(index, 0, 2);
    }

    private IGenerator GetCurrentGenerator()
    {
        MonoBehaviour gen = GetGeneratorByIndex(AlgorithmIndex);
        IGenerator result = gen as IGenerator;
        // If selected generator is missing (e.g. script was removed), fall back to the other
        if (result == null)
        {
            MonoBehaviour fallback = GetFirstAvailableGenerator();
            result = fallback as IGenerator;
            if (result != null)
                Debug.LogWarning("MazeController: Selected generator (index " + AlgorithmIndex + ") is missing or invalid. Using the first available generator. Re-run Maze > Setup Maze Scene to fix.");
        }
        return result;
    }

    private MonoBehaviour GetGeneratorByIndex(int index)
    {
        switch (index)
        {
            case 0:
                return Generator1;
            case 1:
                return Generator2;
            case 2:
                return Generator3;
            default:
                return Generator1;
        }
    }

    private MonoBehaviour GetFirstAvailableGenerator()
    {
        if (Generator1 != null) return Generator1;
        if (Generator2 != null) return Generator2;
        if (Generator3 != null) return Generator3;
        return null;
    }
}
