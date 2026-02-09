using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows "You Win" and a Reset/Play Again button when the player reaches the goal.
/// Hides when the maze is regenerated (e.g. Reset pressed).
/// </summary>
public class WinUI : MonoBehaviour
{
    public MazeController MazeController;
    public GameObject WinPanel;
    public Button ResetButton;

    private void Start()
    {
        if (WinPanel != null)
            WinPanel.SetActive(false);

        if (ResetButton != null)
            ResetButton.onClick.AddListener(OnResetClicked);
    }

    private void OnEnable()
    {
        if (MazeController != null && MazeController.OnMazeRegenerated != null)
            MazeController.OnMazeRegenerated.AddListener(HideWin);
    }

    private void OnDisable()
    {
        if (MazeController != null && MazeController.OnMazeRegenerated != null)
            MazeController.OnMazeRegenerated.RemoveListener(HideWin);
    }

    public void ShowWin()
    {
        if (WinPanel != null)
            WinPanel.SetActive(true);
    }

    public void HideWin()
    {
        if (WinPanel != null)
            WinPanel.SetActive(false);
    }

    private void OnResetClicked()
    {
        if (MazeController != null)
            MazeController.Regenerate();
    }
}
