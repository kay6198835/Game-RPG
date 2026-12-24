using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private List<Vector2Int> spawnPosition;
    [SerializeField] private MapModel mapModel;
    [SerializeField] private RoomModel roomModel;
    [SerializeField] private float paddingPosition;
    [SerializeField] private float maxPadding;
    [SerializeField] private Vector2 positionRandom;
    private IObjectPoolService objectPoolManager;

    // Runtime wave state of the current room; never serialized. _spawnOrder holds every enemy of the room in
    // the random order RoomModel picked them; each wave takes the next slice of it.
    private readonly List<EnemyModal> _spawnOrder = new List<EnemyModal>();
    private int _cursor;
    private int _waveCount;
    private int _wavesSpawned;
    private Coroutine _nextWave;
    private WaitForSeconds _waveDelay;

    [Inject]
    public void Construct(IObjectPoolService objectPoolManager)
    {
        this.objectPoolManager = objectPoolManager;
    }
    void Awake()
    {
        _waveDelay = new WaitForSeconds(GameConstants.SettingStats.WAVE_DELAY);
    }
    public void OnEnable()
    {
        EventManager.Resgister(EventID.ON_SPAWN_EXTRA_ENEMY, SpawnExtraEnemy);
        EventManager.Resgister(EventID.ON_ENEMY_DEATH, ReleaseEnemy);
        EventManager.Resgister(EventID.ON_CHECK_WAVE, OnCheckWave);
        EventManager.Resgister(EventID.ON_PLAYER_DEATH, ResetWaves);
    }
    public void OnDisable()
    {
        EventManager.UnResgister(EventID.ON_SPAWN_EXTRA_ENEMY, SpawnExtraEnemy);
        EventManager.UnResgister(EventID.ON_ENEMY_DEATH, ReleaseEnemy);
        EventManager.UnResgister(EventID.ON_CHECK_WAVE, OnCheckWave);
        EventManager.UnResgister(EventID.ON_PLAYER_DEATH, ResetWaves);
        ResetWaves();
    }

    // Called by EnemyManager when RoomGeneraterController loads an uncleared combat room.
    public void SpawnRoom(List<Vector2Int> positions)
    {
        ResetWaves();
        spawnPosition = positions;
        if (spawnPosition == null || spawnPosition.Count == 0)
        {
            Debug.LogError($"[{nameof(EnemySpawner)}] SpawnRoom: combat room has no Tile_Spawn_Enemy marker — doors stay shut");
            return;
        }
        roomModel = mapModel.GetRandomRoom();
        if (roomModel == null)
        {
            Debug.LogError($"[{nameof(EnemySpawner)}] SpawnRoom: MapModel returned no RoomModel — doors stay shut");
            return;
        }
        SpawnRoomEnemies(in spawnPosition);
    }

    // Called by EnemyManager for a BossRoom: one MapModel.EnemyModalBoss at a random spawn marker.
    // Does not draw from the MapModel shuffle-bag.
    public void SpawnBoss(List<Vector2Int> positions)
    {
        ResetWaves();
        BossModal boss = mapModel != null ? mapModel.EnemyModalBoss : null;
        if (boss == null || boss.Prefab == null)
        {
            Debug.LogError($"[{nameof(EnemySpawner)}] SpawnBoss: MapModel has no EnemyModalBoss prefab — doors stay shut");
            return;
        }
        if (positions == null || positions.Count == 0)
        {
            Debug.LogError($"[{nameof(EnemySpawner)}] SpawnBoss: boss room has no Tile_Spawn_Enemy marker — doors stay shut");
            return;
        }
        GameObject instance = objectPoolManager.Spawn(boss.Prefab, positions[Random.Range(0, positions.Count)], Quaternion.identity);
        // Not ApplyData(): that one only knows Entity, and a boss may be a Boss with its own BossData.
        if (instance != null && instance.TryGetComponent(out ICharacter character))
        {
            CharacterData data = boss.Data;
            if (data == null && character.Core is CoreBase core) data = core.Data;
            if (data != null) character.SetCharacterData(data);
        }
        Debug.Log($"[{nameof(EnemySpawner)}] Spawned boss {boss.Prefab.name}.");
        EventManager.Emit(EventID.ON_DONE_SPAWN_ENEMY, 1);
    }
    private List<EnemySpawnEntry> GetRoomSpawnSet()
    {
        if (roomModel == null)
        {
            Debug.LogWarning("GetRoomSpawnSet: roomModel is null");
            return new List<EnemySpawnEntry>();
        }
        return roomModel.GetSpawnSet(_spawnOrder);
    }

    public void ReleaseEnemy(object obj = null)
    {
        objectPoolManager.Despawn((GameObject)obj);
    }

    // Loads the room's whole spawn list once (RoomModel's random pick order) and spawns the first wave.
    public void SpawnRoomEnemies(in List<Vector2Int> spawnPosition)
    {
        List<EnemySpawnEntry> set = GetRoomSpawnSet();
        if (set == null || set.Count == 0)
        {
            Debug.LogError($"[{nameof(EnemySpawner)}] SpawnRoomEnemies: RoomModel spawn set is empty — doors stay shut");
            return;
        }
        if (spawnPosition == null || spawnPosition.Count == 0)
        {
            Debug.LogError($"[{nameof(EnemySpawner)}] SpawnRoomEnemies: spawnPosition is empty — doors stay shut");
            return;
        }
        _spawnOrder.RemoveAll(e => e == null || e.Prefab == null);
        if (_spawnOrder.Count == 0)
        {
            Debug.LogError($"[{nameof(EnemySpawner)}] SpawnRoomEnemies: room {roomModel.name} spawned 0 enemies (no entry has a prefab) — doors stay shut");
            return;
        }
        _waveCount = Mathf.Clamp(roomModel.WaveCount, 1, _spawnOrder.Count);
        Debug.Log($"[{nameof(EnemySpawner)}] Room {roomModel.name}: {_spawnOrder.Count} enemies in {_waveCount} wave(s).");
        SpawnWave();
    }

    // Enemies of the next wave: what is left divided by the waves left, rounded up, so the first waves
    // take the remainder (7 in 3 waves = 3, 2, 2).
    public static int WaveSize(int enemiesLeft, int wavesLeft)
    {
        if (enemiesLeft <= 0) return 0;
        if (wavesLeft <= 1) return enemiesLeft;
        return (enemiesLeft + wavesLeft - 1) / wavesLeft;
    }

    private void SpawnWave()
    {
        int take = WaveSize(_spawnOrder.Count - _cursor, _waveCount - _wavesSpawned);
        for (int i = 0; i < take; i++)
        {
            EnemyModal enemyModal = _spawnOrder[_cursor + i];
            positionRandom = spawnPosition[Random.Range(0, spawnPosition.Count)];
            GameObject enemy = objectPoolManager.Spawn(enemyModal.Prefab, positionRandom + Utility.RandomPaddingDistace(-maxPadding, maxPadding), Quaternion.identity);
            ApplyData(enemy, enemyModal.Data);
        }
        _cursor += take;
        _wavesSpawned++;
        Debug.Log($"[{nameof(EnemySpawner)}] Spawned wave {_wavesSpawned}/{_waveCount}: {take} enemies in room {roomModel.name}.");
        EventManager.Emit(EventID.ON_DONE_SPAWN_ENEMY, take);
    }

    // RoomCell asks when its alive count reaches 0. Filling Remaining keeps the doors shut; the next wave
    // spawns after WAVE_DELAY. A second ask during the delay (an extra enemy died) starts no second wave.
    private void OnCheckWave(object obj = null)
    {
        if (obj is not WaveCheckRequest request) return;
        int remaining = _waveCount - _wavesSpawned;
        if (remaining <= 0) return;
        request.Remaining = remaining;
        if (_nextWave == null) _nextWave = StartCoroutine(SpawnNextWave());
    }

    private IEnumerator SpawnNextWave()
    {
        yield return _waveDelay;
        _nextWave = null;
        if (_waveCount - _wavesSpawned <= 0) yield break;
        SpawnWave();
    }

    private void ResetWaves(object obj = null)
    {
        if (_nextWave != null)
        {
            StopCoroutine(_nextWave);
            _nextWave = null;
        }
        _spawnOrder.Clear();
        _cursor = 0;
        _waveCount = 0;
        _wavesSpawned = 0;
    }

    // it for behavior spawn extra enemy like ability enemy, trap, skill boss. Use RequestSpawnEnemy
    public void SpawnExtraEnemy(object obj = null)
    {
        if (obj is not RequestSpawnEnemy spawnEnemy || spawnEnemy.prefab == null)
        {
            Debug.LogWarning($"[{nameof(EnemySpawner)}] SpawnExtraEnemy: payload is not a RequestSpawnEnemy with a prefab");
            return;
        }
        SpawnRequest(spawnEnemy);
    }

    private GameObject SpawnRequest(RequestSpawnEnemy request)
    {
        GameObject enemy = objectPoolManager.Spawn(request.prefab, request.positionSpawn, Quaternion.identity);
        ApplyData(enemy, request.data);
        return enemy;
    }

    // Runs after the pool re-enabled the enemy (EntityVitalStats.OnEnable() reset its modifiers), so the
    // weapon and abilities from the data are equipped on top of a clean stat profile.
    private void ApplyData(GameObject enemy, EntityData data)
    {
        if (enemy == null || !enemy.TryGetComponent(out Entity entity)) return;
        EntityData applied = data != null ? data : entity.Data;
        if (applied == null) return;
        entity.SetCharacterData(applied);
    }
}

public class RequestSpawnEnemy
{
    public Vector2 positionSpawn;
    public GameObject prefab;
    // Null keeps the prefab's own EntityData.
    public EntityData data;
}

public class WaveCheckRequest
{
    // Waves still to spawn in the current room. RoomCell resets it to 0 before each ON_CHECK_WAVE.
    public int Remaining;
}