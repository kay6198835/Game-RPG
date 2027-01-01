using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MapModel", menuName = "Game/Map Model")]
public class MapModel : EntityModel
{
    public List<RoomModel> fullRoomList = new List<RoomModel>();

    // The one boss every BossRoom of this map spawns, with its own data.
    [SerializeField] private BossModal enemyModalBoss;
    public BossModal EnemyModalBoss => enemyModalBoss;

    // Each draw picks among this many of the lightest rooms left, so heavy rooms come late in a run.
    private const int LightestRoomChoices = 3;

    private List<RoomModel> _pool = new List<RoomModel>();

    /// <summary>Starts a new run: the asset outlives the scene, so the bag must not carry over.</summary>
    public void ResetBag() => _pool.Clear();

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
            _pool.Sort((a, b) => a.WeightBudget.CompareTo(b.WeightBudget));
        }

        int picked = Random.Range(0, Mathf.Min(LightestRoomChoices, _pool.Count));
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
