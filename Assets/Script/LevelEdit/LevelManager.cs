using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using VContainer;

// Runtime room data for the in-game map flow: the tile catalogue, the tilemaps rooms are drawn on, and the
// room objects (bonfire, shop, monuments) spawned from the pool at TileSO.spawnPrefab markers.
// Lives under Room/Grid; RoomGeneraterController owns it by reference.
// Room authoring (Save / Load / Edit / Delete / Import) is LevelEditorTool, kept out of this flow.
public class LevelManager : MonoBehaviour
{
    [SerializeField] private List<Tilemap> genmap = new List<Tilemap>();
    [SerializeField] private List<TileSO> _listTiles;

    private IObjectPoolService _pool;
    private Dictionary<string, GameObject> _spawnPrefabs;
    private readonly List<GameObject> _roomObjects = new List<GameObject>();

    [Inject]
    public void Construct(IObjectPoolService pool)
    {
        _pool = pool;
    }

    public bool TryGetSpawnPrefab(string tileName, out GameObject prefab)
    {
        if (_spawnPrefabs == null)
        {
            _spawnPrefabs = new Dictionary<string, GameObject>();
            foreach (TileSO tile in _listTiles)
            {
                if (tile != null && tile.spawnPrefab != null) _spawnPrefabs[tile.name] = tile.spawnPrefab;
            }
        }
        return _spawnPrefabs.TryGetValue(tileName, out prefab);
    }

    public void SpawnRoomObject(GameObject prefab, Vector3 worldPosition)
    {
        if (_pool == null)
        {
            Debug.LogError($"[{nameof(LevelManager)}] No IObjectPoolService injected; cannot spawn {prefab.name}.");
            return;
        }
        GameObject roomObject = _pool.Spawn(prefab, worldPosition, Quaternion.identity);
        if (roomObject != null) _roomObjects.Add(roomObject);
    }

    public void DespawnRoomObjects()
    {
        foreach (GameObject roomObject in _roomObjects)
        {
            if (roomObject != null) _pool.Despawn(roomObject);
        }
        _roomObjects.Clear();
    }

    /// <summary>
    /// Wrapper: seal tất cả Tile_Door có hướng không nằm trong <paramref name="directions"/>.
    /// Logic xử lý thực tế nằm ở <see cref="Utility.SealUnusedDoors"/>.
    /// </summary>
    public void SealUnusedDoors(Vector2[] directions)
    {
        TileBase roomTile = _listTiles.Find(t => t.name == GameConstants.TileName.ROOM)?.tile;
        TileBase doorTile = _listTiles.Find(t => t.name == GameConstants.TileName.DOOR)?.tile;
        if (roomTile == null || doorTile == null) return;

        Utility.SealUnusedDoors(directions, genmap, roomTile, doorTile);
    }

    /// <summary>
    /// Wrapper: trả về vị trí world của cụm Tile_Door nằm trên cạnh wall theo <paramref name="direction"/>.
    /// Logic xử lý thực tế nằm ở <see cref="Utility.GetDoorWorldPosition"/>.
    /// </summary>
    public Vector2 GetDoorWorldPosition(Vector2 direction)
    {
        TileBase roomTile = _listTiles.Find(t => t.name == GameConstants.TileName.ROOM)?.tile;
        TileBase doorTile = _listTiles.Find(t => t.name == GameConstants.TileName.DOOR)?.tile;
        if (roomTile == null || doorTile == null) return Vector2.zero;

        return Utility.GetDoorWorldPosition(direction, genmap, roomTile, doorTile);
    }

    public List<TileSO> GetTileSOs() => _listTiles;
    public List<Tilemap> GetTilemaps() => genmap;
}

[System.Serializable]
public class LevelData
{
    //Do not change parameter name or spell
    public List<string> tiles = new List<string>();
    public List<Vector3Int> poses = new List<Vector3Int>();
    public List<int> layerIndices = new List<int>();
    public LevelData() { }
    public LevelData(LevelData other)
    {
        this.tiles = new List<string>(other.tiles);
        this.poses = new List<Vector3Int>(other.poses);
        this.layerIndices = new List<int>(other.layerIndices);
    }

    public void CopyData(LevelData other)
    {
        this.tiles = new List<string>(other.tiles);
        this.poses = new List<Vector3Int>(other.poses);
        this.layerIndices = new List<int>(other.layerIndices);
    }

    public void Clear()
    {
        tiles.Clear();
        poses.Clear();
        layerIndices.Clear();
    }
}