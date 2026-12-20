using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

// Wave spawning: EnemySpawner spawns RoomModel's random pick order in RoomModel.WaveCount slices, and
// RoomCell asks ON_CHECK_WAVE before it clears the room.
public class EnemyWaveTests
{
    private readonly List<Object> _created = new List<Object>();
    private Random.State _randomState;
    private int _doorEvents;

    [SetUp]
    public void SaveRandom()
    {
        _randomState = Random.state;
        Random.InitState(20261221);
        _doorEvents = 0;
    }

    [TearDown]
    public void Cleanup()
    {
        Random.state = _randomState;
        TestSupport.DestroyAll(_created);
    }

    [TestCase(6, 2, new[] { 3, 3 })]
    [TestCase(5, 2, new[] { 3, 2 })]
    [TestCase(7, 3, new[] { 3, 2, 2 })]
    [TestCase(4, 1, new[] { 4 })]
    [TestCase(2, 2, new[] { 1, 1 })]
    public void WaveSize_SplitsEvenly_FirstWavesTakeRemainder(int total, int waveCount, int[] expected)
    {
        var sizes = new List<int>();
        int left = total;
        for (int wave = 0; wave < waveCount; wave++)
        {
            int take = EnemySpawner.WaveSize(left, waveCount - wave);
            sizes.Add(take);
            left -= take;
        }

        CollectionAssert.AreEqual(expected, sizes);
        Assert.AreEqual(0, left);
    }

    [Test]
    public void WaveSize_NothingLeft_ReturnsZero()
    {
        Assert.AreEqual(0, EnemySpawner.WaveSize(0, 3));
    }

    [Test]
    public void GetSpawnSet_PickOrder_HoldsOneElementPerSpawnedEnemy()
    {
        var a = new EnemyModal { weight = 5, rarityTier = RarityTierEnemy.Common };
        var b = new EnemyModal { weight = 6, rarityTier = RarityTierEnemy.Rare };
        RoomModel room = ScriptableObject.CreateInstance<RoomModel>();
        _created.Add(room);
        TestSupport.SetField(room, "enemiesOfRoom", new List<EnemyModal> { a, b });
        TestSupport.SetField(room, "weightBudget", 60);
        var order = new List<EnemyModal> { a };

        List<EnemySpawnEntry> set = room.GetSpawnSet(order);

        Assert.AreEqual(set.Sum(e => e.count), order.Count);
        foreach (EnemySpawnEntry entry in set)
            Assert.AreEqual(entry.count, order.Count(e => e == entry.enemy));
    }

    private RoomCell NewRoomCell()
    {
        var go = new GameObject("QAWaveRoomCell");
        _created.Add(go);
        return go.AddComponent<RoomCell>();
    }

    private void OnOpenDoor(object _) => _doorEvents++;

    [Test]
    public void RoomCell_WavesRemaining_KeepsDoorShut()
    {
        RoomCell room = NewRoomCell();
        int remaining = 1;
        int asks = 0;
        Action<object> spawner = obj =>
        {
            asks++;
            if (obj is WaveCheckRequest request) request.Remaining = remaining;
        };
        EventManager.Resgister(EventID.ON_CHECK_WAVE, spawner);
        EventManager.Resgister(EventID.ON_OPEN_DOOR, OnOpenDoor);
        try
        {
            room.OnDoneSpawnEnemy(1);
            room.OnEnemyDeath();
            Assert.AreEqual(1, asks);
            Assert.AreEqual(0, _doorEvents, "door opened while a wave was still to come");

            remaining = 0;
            room.OnDoneSpawnEnemy(2);
            room.OnEnemyDeath();
            room.OnEnemyDeath();
            Assert.AreEqual(2, asks);
            Assert.AreEqual(1, _doorEvents, "door did not open after the last wave");
        }
        finally
        {
            EventManager.UnResgister(EventID.ON_CHECK_WAVE, spawner);
            EventManager.UnResgister(EventID.ON_OPEN_DOOR, OnOpenDoor);
        }
    }

    [Test]
    public void RoomCell_ExtraEnemyDuringDelay_StaysCounted()
    {
        RoomCell room = NewRoomCell();
        room.OnSpawnExtraEnemy();
        room.OnDoneSpawnEnemy(3);
        Assert.AreEqual(4, room.EnemyCount);
    }

    [Test]
    public void RoomCell_StrayDeaths_DoNotLeakIntoNextSpawn()
    {
        RoomCell room = NewRoomCell();
        room.OnEnemyDeath();
        room.OnEnemyDeath();
        room.OnDoneSpawnEnemy(1);
        Assert.AreEqual(1, room.EnemyCount);
    }
}
