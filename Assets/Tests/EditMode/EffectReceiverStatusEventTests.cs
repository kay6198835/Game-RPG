using System.Collections.Generic;
using System.Runtime.Serialization;
using NUnit.Framework;
using UnityEngine;

// StatusesChanged contract (design/ux/status-effect-icons.md 9.1). Awake does not run in EditMode, so the
// receiver has no stat handler and no input: ApplyStatus only touches the registry. Expiry (Removed) needs
// Time.time to advance and is covered by Play Mode / QA.
public class EffectReceiverStatusEventTests
{
    private GameObject _go;
    private EntityEffectReceiver _receiver;
    private ScriptableObject _effect;
    private readonly List<(StatusChangeKind kind, StatusIconData data)> _events = new();

    [SetUp]
    public void SetUp()
    {
        _go = new GameObject("ReceiverUnderTest");
        _receiver = _go.AddComponent<EntityEffectReceiver>();
        _effect = ScriptableObject.CreateInstance<UIFlow.StatusIconConfig>();
        _events.Clear();
        _receiver.StatusesChanged += (kind, data) => _events.Add((kind, data));
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_go);
        Object.DestroyImmediate(_effect);
    }

    private StatusRequest Request(AbilityContext context, StatusType type = StatusType.Slow) => new()
    {
        Effect = _effect,
        StatusType = type,
        MaxModifiers = new StatModifierGroup(new List<StatModifier>()),
        Duration = 5f,
        Context = context,
    };

    private static AbilityContext KeyedContext() => new()
    {
        AbilityInstance = (AbilityInstance)FormatterServices.GetUninitializedObject(typeof(AbilityInstance)),
    };

    [Test]
    public void Added_FiresOnce_WithDto()
    {
        _receiver.ApplyStatus(Request(KeyedContext(), StatusType.Weaken));
        Assert.AreEqual(1, _events.Count);
        Assert.AreEqual(StatusChangeKind.Added, _events[0].kind);
        Assert.AreEqual(StatusType.Weaken, _events[0].data.Type);
        Assert.AreEqual(5f, _events[0].data.Duration);
        Assert.AreNotEqual(0, _events[0].data.Id);
    }

    [Test]
    public void SameKey_FiresRefreshed_SameId_OneEntry()
    {
        AbilityContext context = KeyedContext();
        _receiver.ApplyStatus(Request(context));
        _receiver.ApplyStatus(Request(context));
        Assert.AreEqual(2, _events.Count);
        Assert.AreEqual(StatusChangeKind.Refreshed, _events[1].kind);
        Assert.AreEqual(_events[0].data.Id, _events[1].data.Id);
        var buffer = new List<StatusIconData>();
        Assert.AreEqual(1, _receiver.CopyStatuses(buffer));
    }

    [Test]
    public void ClearAll_FiresClearedOnce_NoRemoved()
    {
        _receiver.ApplyStatus(Request(KeyedContext()));
        _receiver.ApplyStatus(Request(KeyedContext(), StatusType.Haste));
        _events.Clear();
        _receiver.ClearAllStatuses();
        Assert.AreEqual(1, _events.Count);
        Assert.AreEqual(StatusChangeKind.Cleared, _events[0].kind);
    }

    [Test]
    public void ClearAll_WhenEmpty_FiresNothing()
    {
        _receiver.ClearAllStatuses();
        Assert.AreEqual(0, _events.Count);
    }

    [Test]
    public void CopyStatuses_KeepsInsertionOrder_UniqueIds()
    {
        _receiver.ApplyStatus(Request(KeyedContext(), StatusType.Slow));
        _receiver.ApplyStatus(Request(KeyedContext(), StatusType.Haste));
        var buffer = new List<StatusIconData>();
        Assert.AreEqual(2, _receiver.CopyStatuses(buffer));
        Assert.AreEqual(StatusType.Slow, buffer[0].Type);
        Assert.AreEqual(StatusType.Haste, buffer[1].Type);
        Assert.AreNotEqual(buffer[0].Id, buffer[1].Id);
    }
}
