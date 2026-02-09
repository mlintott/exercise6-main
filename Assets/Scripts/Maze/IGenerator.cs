using System.Collections;

/// <summary>
/// Interface for maze generators. All algorithms implement this so we can swap them easily.
/// </summary>
public interface IGenerator
{
    GridData Generate(int seed, int width, int height);

    /// <summary>
    /// Generate step-by-step for visualization. Yields the current GridData after each logical step.
    /// </summary>
    IEnumerator GenerateAnimated(int seed, int width, int height);
}
