using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;
using VContainer;
[RequireComponent(typeof(RoomGeneraterController))]
public class RoomGridController : BaseGrid<RoomCell>
{
    [SerializeField] public RoomGeneraterController roomGeneraterController;
    [SerializeField] private int _startIndex;
    [SerializeField] private int _endIndex;
    private int enemyCount = 0;
    private PlayerManager _playerManager;
    /// <summary>The room the player is in, cleared or not. Null until the maze is loaded.</summary>
    public RoomCell CurrentRoom => _current;
    public override void Setting(int columns, int rows)
    {
        base.Setting(columns, rows);
        roomGeneraterController = GetComponent<RoomGeneraterController>();
        Vector2 position = new Vector2(MazeController.Instance.GetCellStart().Column, MazeController.Instance.GetCellStart().Row);
        _startIndex = CaculateIndex(position);

        position.y = MazeController.Instance.GetCellEnd().Row;
        position.x = MazeController.Instance.GetCellEnd().Column;
        _endIndex = CaculateIndex(position);
        roomGeneraterController.Setting(_startIndex, _endIndex, _list.Count, IndexBeforeEnd());
    }

    // The end cell is a dead end of the maze, so its only door leads to the room every path to the boss crosses.
    private int IndexBeforeEnd()
    {
        Cell end = MazeController.Instance.GetCellEnd();
        int row = end.Row;
        int column = end.Column;
        if (end.Doors[GameConstants.Direction.Name.TOP] != STATUS_DOOR.DISABLE) row--;
        else if (end.Doors[GameConstants.Direction.Name.BOTTOM] != STATUS_DOOR.DISABLE) row++;
        else if (end.Doors[GameConstants.Direction.Name.LEFT] != STATUS_DOOR.DISABLE) column--;
        else if (end.Doors[GameConstants.Direction.Name.RIGHT] != STATUS_DOOR.DISABLE) column++;
        return CaculateIndex(new Vector2(column, row));
    }
    public void OnEnable()
    {
        EventManager.Resgister(EventID.ON_LOAD_MAZE_DONE, OnDoneLoadRoomGrid);
        EventManager.Resgister(EventID.ON_OPEN_DOOR, DeleteDoorTileMap);
        EventManager.Resgister(EventID.ON_PLAYER_ON_DOOR, ClearRoom);
        EventManager.Resgister(EventID.ON_ENEMY_DEATH, OnEnemyDeath);
        EventManager.Resgister(EventID.ON_DONE_SPAWN_ENEMY, OnDoneSpawnEnemy);
        EventManager.Resgister(EventID.ON_SPAWN_EXTRA_ENEMY, OnSpawnExtraEnemy);
    }
    public void OnDisable()
    {
        EventManager.UnResgister(EventID.ON_LOAD_MAZE_DONE, OnDoneLoadRoomGrid);
        EventManager.UnResgister(EventID.ON_OPEN_DOOR, DeleteDoorTileMap);
        EventManager.UnResgister(EventID.ON_PLAYER_ON_DOOR, ClearRoom);
        EventManager.UnResgister(EventID.ON_ENEMY_DEATH, OnEnemyDeath);
        EventManager.UnResgister(EventID.ON_DONE_SPAWN_ENEMY, OnDoneSpawnEnemy);
        EventManager.UnResgister(EventID.ON_SPAWN_EXTRA_ENEMY, OnSpawnExtraEnemy);
    }

    [Inject]
    public void Construct(PlayerManager playerManager)
    {
        _playerManager = playerManager;
    }

    public void OnEnemyDeath(object obj = null)
    {
        _current.OnEnemyDeath();
    }

    public void OnDoneSpawnEnemy(object obj = null)
    {
        _current.OnDoneSpawnEnemy((int)obj);
    }

    public void OnSpawnExtraEnemy(object obj = null)
    {
        _current.OnSpawnExtraEnemy();
    }

    // This method is called when the player interacts with a door to transition to the next room.
    public void OnLoadMap(Vector2 directionToNextMap)
    {
        _next = GetNext(directionToNextMap);
        int index = CaculateIndex(_next.GetGridPosition());
        //Check why can't get right GetStartDoorPosition when go to room the first time


        _current = _next;
        _current.UpdateStatusDoor(directionToNextMap);
        this.roomGeneraterController.LoadRoom(index, _current);
        _current.GetStartDoorPosition(-directionToNextMap);
        roomGeneraterController.SetNextRoom(_next.StartDoorPosition);
        _next = null;
        EventManager.Emit(EventID.ON_LOAD_MAP, index);
    }

    // This method is called when the maze generation is done, and it loads the initial room based on the start index.
    public void OnDoneLoadRoomGrid(object obj = null)
    {
        _current = GetValue(_startIndex);
        this.roomGeneraterController.LoadRoom(_startIndex, _current);
        _playerManager.SetPlayerPosition(_current.transform.position);
    }
    public void ClearRoom(object obj = null)
    {
        roomGeneraterController.ClearRoom(_current);
        this.OnLoadMap((Vector2)obj);
    }

    private void DeleteDoorTileMap(object obj = null)
    {
        roomGeneraterController.DeleteDoorTileMap(_current);
    }
}
