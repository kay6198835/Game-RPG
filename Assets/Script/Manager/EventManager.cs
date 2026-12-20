using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class EventManager
{
    public static Dictionary<EventID, Action<object>> _events = new();

    public static void Resgister(EventID eventID, Action<object> action)
    {
        if (!_events.ContainsKey(eventID))
        {
            _events.Add(eventID, action);
        }
        else
        {
            _events[eventID] += action;
        }
    }

    public static void UnResgister(EventID eventID, Action<object> action)
    {
        if (_events.ContainsKey(eventID))
        {
            _events[eventID] -= action;
        }
    }

    public static void Emit(EventID eventID, object obj = null)
    {
        if (_events.ContainsKey(eventID))
        {
            _events[eventID]?.Invoke(obj);
        }
    }
}

public enum EventID
{
    ON_PLAYER_ON_DOOR,
    ON_PLAYER_DEATH,
    ON_REALOAD_GAME,
    ON_LOAD_MAZE_DONE,
    ON_LOAD_MAP,
    ON_OPEN_DOOR,
    ON_ROOM_CLEARED,
    ON_GET_SPAWN_POSITIONS,
    ON_DONE_SPAWN_ENEMY,
    ON_SPAWN_EXTRA_ENEMY,
    ON_TEST,
    ON_ENEMY_DEATH,
    ON_ROOM_CLEAR,
    ON_OPEN_STATS_PLAYER_UI,
    ON_CLOSE_STATS_PLAYER_UI,
    ON_INCREASE_STATS_BY_UI,
    ON_DECREASE_STATS_BY_UI,
    ON_CHANGE_STATS_BY_UI_RUN_TIME,
    ON_UPDATE_STATS_BY_UI,
    ON_REVERT_STATS_BY_UI,
    ON_RESTORE_STATS_BY_UI,
    // Allocator -> stats UI: the allocation session was wiped (accept / revert / restore).
    // The view must clear its per-row click counters and re-read StatsSO.StatUnusedBonus.
    ON_RESET_STATS_UI_SESSION,
    ON_DROP_ITEM,
    ON_COLLECT_ITEM,
    // Player vitals were (re)seeded: payload is the player's ICharacter root. UI binds to it here.
    ON_PLAYER_READY,
    // RoomCell -> EnemySpawner when a room's alive count reaches 0: payload is a WaveCheckRequest the
    // spawner fills synchronously with the waves still to come; 0 (or no listener) means the room is cleared.
    ON_CHECK_WAVE,
}

