using UnityEngine;

/// <summary>
/// Grid-based character that traverses the maze. Moves with WASD/arrows; triggers win when reaching the goal.
/// Repositions to start when the maze is regenerated.
/// </summary>
public class PlayerController : MonoBehaviour
{
    public MazeController MazeController;
    public WinUI WinUI;

    private Vector2Int _gridPosition;
    private bool _hasWon;
    private float _nextMoveTime;

    [SerializeField]
    private float moveInterval = 0.12f;

    private void Start()
    {
        if (MazeController != null)
            RepositionToStart();
    }

    private void OnEnable()
    {
        if (MazeController != null && MazeController.OnMazeRegenerated != null)
            MazeController.OnMazeRegenerated.AddListener(OnMazeRegenerated);
    }

    private void OnDisable()
    {
        if (MazeController != null && MazeController.OnMazeRegenerated != null)
            MazeController.OnMazeRegenerated.RemoveListener(OnMazeRegenerated);
    }

    private void OnMazeRegenerated()
    {
        RepositionToStart();
        _hasWon = false;
    }

    private void RepositionToStart()
    {
        Vector2Int start = MazeController.GetStartPosition();
        _gridPosition = start;
        transform.position = new Vector3(start.x + 0.5f, start.y + 0.5f, transform.position.z);
    }

    private void Update()
    {
        if (MazeController == null || _hasWon)
            return;

        if (Time.time < _nextMoveTime)
            return;

        int dx = 0, dy = 0;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) dx = 1;
        else if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) dx = -1;
        else if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) dy = 1;
        else if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) dy = -1;

        if (dx == 0 && dy == 0)
            return;

        int tx = _gridPosition.x + dx;
        int ty = _gridPosition.y + dy;
        if (!MazeController.IsWalkable(tx, ty))
            return;

        _gridPosition = new Vector2Int(tx, ty);
        transform.position = new Vector3(tx + 0.5f, ty + 0.5f, transform.position.z);
        _nextMoveTime = Time.time + moveInterval;

        if (_gridPosition == MazeController.GetGoalPosition())
        {
            _hasWon = true;
            if (WinUI != null)
                WinUI.ShowWin();
        }
    }
}
