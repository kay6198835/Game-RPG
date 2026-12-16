using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(SpriteRenderer))]
public class MapCell : BaseCell
{
    private float CELL_SCALE = GameConstants.SettingStats.GAME_SCALE;
    private float PADDING_SCALE = GameConstants.SettingStats.LENGTH_CELL * 2;
    [SerializeField] private GameObject _top, _left, _right, _bottom;
    [SerializeField] private Color _visitedColor = new Color(0.55f, 0.55f, 0.6f, 1f);
    [SerializeField] private Color _currentColor = Color.white;
    [SerializeField] private Color _bossColor = new Color(0.85f, 0.25f, 0.25f, 1f);
    public Transform StartDoorPosition { get; private set; }
    public bool IsVisited { get; private set; } = false;
    public bool IsBossRoom { get; private set; } = false;
    protected override void Setting()
    {
        if (_cellData == null) return;
        transform.localScale = Vector3.one * CELL_SCALE;
        transform.SetPositionAndRotation(
            MazeController.Instance.MapGrid.transform.position
                + new Vector3(_cellData.Column, -_cellData.Row) * CELL_SCALE * PADDING_SCALE,
            Quaternion.identity);
        _right.transform.SetLocalPositionAndRotation(Vector3.right, _right.transform.rotation);
        _top.transform.SetLocalPositionAndRotation(Vector3.up, _top.transform.rotation);
        _left.transform.SetLocalPositionAndRotation(Vector3.left, _left.transform.rotation);
        _bottom.transform.SetLocalPositionAndRotation(Vector3.down, _bottom.transform.rotation);
        if (_cellData.Doors[GameConstants.Direction.Name.TOP] == STATUS_DOOR.ENEBLE) _top.SetActive(true);
        if (_cellData.Doors[GameConstants.Direction.Name.LEFT] == STATUS_DOOR.ENEBLE) _left.SetActive(true);
        if (_cellData.Doors[GameConstants.Direction.Name.RIGHT] == STATUS_DOOR.ENEBLE) _right.SetActive(true);
        if (_cellData.Doors[GameConstants.Direction.Name.BOTTOM] == STATUS_DOOR.ENEBLE) _bottom.SetActive(true);

        this.gameObject.SetActive(IsVisited);
    }

    public void VisitRoom()
    {
        if (IsVisited) return;
        IsVisited = true;
        this.gameObject.SetActive(IsVisited);
    }

    public void MarkBossRoom() => IsBossRoom = true;

    public void SetCurrent(bool isCurrent)
    {
        if (isCurrent) _spriteRenderer.color = _currentColor;
        else _spriteRenderer.color = IsBossRoom ? _bossColor : _visitedColor;
    }
}
