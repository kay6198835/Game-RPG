using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RoomModel", menuName = "Game/Room Model")]
public class RoomModel : EntityModel
{
    [SerializeField] private List<EnemyModal> enemiesOfRoom = new List<EnemyModal>();
    [SerializeField, Range(0, 500)] private int weightBudget;
    [SerializeField, Range(0f, 1f)] private float overflowPercent = 0.1f;
    // EnemySpawner spawns the room's enemies in this many waves, in the order GetSpawnSet picked them.
    [SerializeField, Range(1, 5)] private int waveCount = 1;
    private readonly List<EnemyModal> candidateEnemies = new List<EnemyModal>();
    private EnemySpawnEntry[] _entries;

    public int WaveCount => waveCount;
    public int WeightBudget => weightBudget;

    // pickOrder, when given, is cleared and filled with one element per enemy in the random order the
    // budget loop picked them; the returned entries group the same picks by type.
    public List<EnemySpawnEntry> GetSpawnSet(List<EnemyModal> pickOrder = null)
    {
        pickOrder?.Clear();
        int n = enemiesOfRoom.Count;
        if (n == 0) return null;

        // cấp/mở rộng scratch nếu số loại đổi
        if (_entries == null || _entries.Length != n)
        {
            _entries = new EnemySpawnEntry[n];
        }
        System.Array.Clear(_entries, 0, n);   // reset dedup mỗi call

        var outList = new List<EnemySpawnEntry>();
        EnemyModal ranDomChosen;
        var weightBudget = this.weightBudget;

        // ----- PHA 1: RANDOM — pick tự do trong nhóm fit, cho trùng loại -----
        int usedRandom = 0;
        while (weightBudget > this.weightBudget * 0.1f)
        {

            SetListCandidate(1, ref weightBudget);
            ranDomChosen = candidateEnemies[Random.Range(0, candidateEnemies.Count)];
            for (int i = 0; i < n; i++)
            {
                if (enemiesOfRoom[i] == ranDomChosen)
                {
                    int idx = i;
                    weightBudget -= enemiesOfRoom[i].weight;
                    Emit(idx, outList);
                    pickOrder?.Add(enemiesOfRoom[idx]);
                    break;
                }
            }
            candidateEnemies.Clear();

        }

        return outList;
    }

    private void SetListCandidate(int retry, ref int weightBudget)
    {
        if (retry > 4)
        {
            candidateEnemies.AddRange(enemiesOfRoom);
            return;
        }
        foreach (var enemy in enemiesOfRoom)
        {
            if (Random.Range(0f, GameConstants.Formula.PERCENT) <= (int)enemy.rarityTier &&
            enemy.weight <= weightBudget)
            {
                candidateEnemies.Add(enemy);
            }
        }
        if (candidateEnemies.Count == 0)
        {
            SetListCandidate(++retry, ref weightBudget);
        }
    }

    private void Emit(int idx, List<EnemySpawnEntry> outList)
    {
        var entry = _entries[idx];
        if (entry == null)
        {
            entry = new EnemySpawnEntry(enemiesOfRoom[idx]); // count = 1
            _entries[idx] = entry;
            outList.Add(entry);
        }
        else
        {
            entry.count++;
        }
    }
}

[System.Serializable]
public class EnemySpawnEntry
{
    public EnemyModal enemy;
    public int count;

    public EnemySpawnEntry(EnemyModal enemy)
    {
        this.enemy = enemy;
        this.count = 1;
    }
}
[System.Serializable]
public class EnemyModal
{
    public GameObject Prefab;
    // Applied by EnemySpawner on every spawn, the way a Champion pick applies PlayerData. Null keeps the prefab's own data.
    public EntityData Data;
    [Range(1, 100)] public int weight;
    public RarityTierEnemy rarityTier;
}
[System.Serializable]
public enum RarityTierEnemy
{
    Common = 50,
    Rare = 30,
    Epic = 15,
    Legendary = 5
}