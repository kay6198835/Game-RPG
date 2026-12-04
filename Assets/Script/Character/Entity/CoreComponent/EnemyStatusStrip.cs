using System;
using System.Collections.Generic;
using UIFlow;
using UnityEngine;

/// <summary>
/// Enemy status icon strip on the enemy world canvas (design/ux/status-effect-icons.md 9.1). Reads the sibling
/// IStatusFeed (EntityEffectReceiver) through the core hub. Pool-safe: subscribes on enable, unsubscribes and
/// hides every icon on disable.
/// </summary>
public class EnemyStatusStrip : EntityCoreComponent<EntityCore>
{
    [SerializeField] private StatusIconStrip strip;

    private IStatusFeed _feed;
    private Func<List<StatusIconData>, int> _source;
    private Action<StatusChangeKind, StatusIconData> _handler;
    private bool _subscribed;
    private static bool _missingFeedLogged;

    protected override void Start()
    {
        base.Start();
        Subscribe();
        if (!_subscribed && !_missingFeedLogged)
        {
            _missingFeedLogged = true;
            Debug.LogWarning($"[EnemyStatusStrip] {name}: no strip or no IStatusFeed on this core; status icons stay hidden.", this);
        }
    }

    private void OnEnable()
    {
        // On the first spawn the core may not have collected its components yet; Start retries.
        Subscribe();
    }

    private void OnDisable()
    {
        if (_subscribed && _feed != null) _feed.StatusesChanged -= _handler;
        _subscribed = false;
        if (strip != null) strip.ResetAll();
    }

    private void Subscribe()
    {
        if (_subscribed || strip == null) return;
        if (_feed == null && (Core == null || !Core.TryGetCapability(out _feed))) return;
        _handler ??= strip.HandleChange;
        _source ??= _feed.CopyStatuses;
        _feed.StatusesChanged += _handler;
        strip.SetSource(_source);
        strip.MarkDirty();
        _subscribed = true;
    }
}
