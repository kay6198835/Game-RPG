using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MapModel", menuName = "Game/Map Model")]
public class MapModel : EntityModel
{
    public List<RoomModel> fullRoomList = new List<RoomModel>();

    // The one boss every BossRoom of this map spawns, with its own data.
    [SerializeField] private BossModal enemyModalBoss;
    public BossModal EnemyModalBoss => enemyModalBoss;

    private List<RoomModel> _pool = new List<RoomModel>();

    public RoomModel GetRandomRoom()
    {
        if (fullRoomList == null || fullRoomList.Count == 0)
        {
            return null;
        }

        if (_pool.Count == 0)
        {
            foreach (var r in fullRoomList)
                if (r != null) _pool.Add(r);
            if (_pool.Count == 0) return null;
        }

        int picked = Random.Range(0, _pool.Count);
        RoomModel room = _pool[picked];
        _pool.RemoveAt(picked);
        return room;
    }
}

// Not an EnemyModal: a boss is not drawn by weight or rarity, and its data is not always EntityData.
[System.Serializable]
public class BossModal
{
    public GameObject Prefab;
    // Must match the prefab: BossData for a Boss, EntityData for an Entity. Null keeps the prefab's own data.
    public CharacterData Data;
}
