using System;
using System.Collections.Generic;
using UnityEngine;

public enum StatusChangeKind { Added, Removed, Refreshed, Cleared }

/// <summary>Read-only view of one live status for display. A copy, never a reference into the registry.</summary>
public readonly struct StatusIconData
{
    /// <summary>Unique per receiver for the whole life of the status. 0 = none.</summary>
    public readonly int Id;
    /// <summary>May be null: the UI shows a two-letter fallback.</summary>
    public readonly Sprite Icon;
    public readonly StatusType Type;
    /// <summary>Time.time at which the status ends.</summary>
    public readonly float EndTime;
    public readonly float Duration;

    public StatusIconData(int id, Sprite icon, StatusType type, float endTime, float duration)
    {
        Id = id;
        Icon = icon;
        Type = type;
        EndTime = endTime;
        Duration = duration;
    }
}

/// <summary>Read side of the status registry (EffectReceiverBase), for UI. The write side is IEffectReceiver.</summary>
public interface IStatusFeed
{
    /// <summary>Fired after the status list changed. A full clear fires Cleared once (data = default).</summary>
    event Action<StatusChangeKind, StatusIconData> StatusesChanged;

    /// <summary>Copies the live statuses into buffer (cleared first), in insertion order. Returns the count.</summary>
    int CopyStatuses(List<StatusIconData> buffer);
}
