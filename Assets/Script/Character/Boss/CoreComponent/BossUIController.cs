using System;
using System.Collections.Generic;
using UIFlow;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Boss HP bar and status icons. Redraws on change events, never per frame.</summary>
public class BossUIController : CoreComponentBase<BossCore>
{
    [SerializeField] private Slider slider;
    [SerializeField] private StatusIconStrip strip;

    private IVitalComponent<BossCore> vital;
    private IStatService<BossCore> stats;
    private IStatusFeed feed;
    private Func<List<StatusIconData>, int> statusSource;
    private Action<StatusChangeKind, StatusIconData> statusHandler;
    private bool subscribed;

    protected override void Start()
    {
        base.Start();
        Subscribe();
    }

    // On the first spawn the core may not have collected its components yet; Start tries again.
    private void OnEnable() => Subscribe();

    private void OnDisable()
    {
        if (!subscribed) return;
        subscribed = false;
        vital.CurrentStatsChanged -= OnCurrentStatChanged;
        stats.UnResignStatsChange(OnMaxStatChanged);
        if (strip == null || feed == null) return;
        feed.StatusesChanged -= statusHandler;
        strip.ResetAll();
    }

    private void Subscribe()
    {
        if (subscribed || Core == null) return;
        if (!Core.TryGetCapability(out vital) || !Core.TryGetCapability(out stats)) return;
        subscribed = true;
        vital.CurrentStatsChanged += OnCurrentStatChanged;
        stats.ResignStatsChange(OnMaxStatChanged);
        RefreshHealth();

        if (strip == null || !Core.TryGetCapability(out feed)) return;
        statusHandler ??= strip.HandleChange;
        statusSource ??= feed.CopyStatuses;
        feed.StatusesChanged += statusHandler;
        strip.SetSource(statusSource);
        strip.MarkDirty();
    }

    private void OnCurrentStatChanged(VitalStatType type)
    {
        if (type == VitalStatType.HP) RefreshHealth();
    }

    private void OnMaxStatChanged(StatType type)
    {
        if (type == StatType.HP) RefreshHealth();
    }

    private void RefreshHealth()
    {
        if (slider == null) return;
        float max = stats.GetStatValue(StatType.HP);
        if (max > 0f) slider.value = vital.GetCurrentStatValue(VitalStatType.HP) / max;
    }
}
