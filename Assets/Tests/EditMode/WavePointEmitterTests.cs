using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// Position reports: WavePointEmitter calls back once per point of a wave, and a Delivery chains into another.
public class WavePointEmitterTests
{
    private readonly List<Object> _created = new();

    private sealed class RecordingPayload : PayloadEffectBase
    {
        public int Calls;
        public override void Apply(AbilityContext context) => Calls++;
    }

    private sealed class RecordingDelivery : DeliveryEffectBase
    {
        public readonly List<Vector3> Points = new();
        public readonly List<float> Radii = new();
        public override void Apply(AbilityContext context)
        {
            Points.Add(context.TargetPoint);
            Radii.Add(context.AreaRadius);
        }
        public void Report(AbilityContext context) => ApplyOnHitEffects(context);
        public void Add(AbilityEffectDefinition effect) => SubEffects.Add(effect);
    }

    [TearDown]
    public void TearDown() => TestSupport.DestroyAll(_created);

    private T NewEffect<T>() where T : ScriptableObject
    {
        T effect = ScriptableObject.CreateInstance<T>();
        _created.Add(effect);
        return effect;
    }

    private GameObject NewObject(params System.Type[] components)
    {
        var go = new GameObject("WavePointEmitterTests", components);
        _created.Add(go);
        return go;
    }

    private WavePointEmitter NewSpawner(AbilityContext context, System.Action<AbilityContext> callback, params Vector2[][] waves)
    {
        var spawner = NewObject(typeof(WavePointEmitter)).GetComponent<WavePointEmitter>();
        spawner.transform.position = new Vector3(10f, 0f, 0f);
        var list = new List<ImpactWave>();
        foreach (Vector2[] points in waves) list.Add(new ImpactWave { points = points });
        TestSupport.SetField(spawner, "waves", list);
        TestSupport.SetField(spawner, "_context", context);
        TestSupport.SetField(spawner, "_callback", callback);
        return spawner;
    }

    [Test]
    public void OnArrowImpact_OneWave_RunsNestedDeliveryOncePerPointOfThatWaveOnly()
    {
        var outer = NewEffect<RecordingDelivery>();
        var inner = NewEffect<RecordingDelivery>();
        outer.Add(inner);
        var context = new AbilityContext { TargetPoint = Vector3.one };
        WavePointEmitter spawner = NewSpawner(context, outer.Report,
            new[] { new Vector2(1f, 2f) }, new[] { new Vector2(-3f, 0f), new Vector2(0f, 4f) });

        spawner.OnArrowImpact(0);
        Assert.AreEqual(new List<Vector3> { new Vector3(11f, 2f, 0f) }, inner.Points);

        spawner.OnArrowImpact(1);
        Assert.AreEqual(3, inner.Points.Count);
        Assert.AreEqual(new Vector3(7f, 0f, 0f), inner.Points[1]);
        Assert.AreEqual(new Vector3(10f, 4f, 0f), inner.Points[2]);
        Assert.AreEqual(Vector3.one, context.TargetPoint, "TargetPoint was not restored");
    }

    [Test]
    public void OnArrowImpact_PassesTheRadiusOfThatWaveAndRestoresIt()
    {
        var inner = NewEffect<RecordingDelivery>();
        var context = new AbilityContext { AreaRadius = 9f };
        WavePointEmitter spawner = NewSpawner(context, inner.Apply);
        TestSupport.SetField(spawner, "waves", new List<ImpactWave>
        {
            new ImpactWave { points = new[] { Vector2.zero }, radius = 1f },
            new ImpactWave { points = new[] { Vector2.zero }, radius = 1.25f }
        });

        spawner.OnArrowImpact(0);
        spawner.OnArrowImpact(1);

        Assert.AreEqual(new List<float> { 1f, 1.25f }, inner.Radii);
        Assert.AreEqual(9f, context.AreaRadius, "AreaRadius was not restored");
    }

    [Test]
    public void OnArrowImpact_WaveOutOfRange_DoesNothing()
    {
        int calls = 0;
        WavePointEmitter spawner = NewSpawner(new AbilityContext(), _ => calls++, new[] { Vector2.zero });

        spawner.OnArrowImpact(1);
        spawner.OnArrowImpact(-1);

        Assert.AreEqual(0, calls);
    }

    [Test]
    public void ApplyOnHitEffects_NoTarget_RunsDeliveriesAndSkipsPayloads()
    {
        var outer = NewEffect<RecordingDelivery>();
        var inner = NewEffect<RecordingDelivery>();
        var payload = NewEffect<RecordingPayload>();
        outer.Add(payload);
        outer.Add(inner);

        outer.Report(new AbilityContext());

        Assert.AreEqual(1, inner.Points.Count);
        Assert.AreEqual(0, payload.Calls);
    }

    [Test]
    public void ApplyOnHitEffects_WithTarget_RunsBoth()
    {
        var outer = NewEffect<RecordingDelivery>();
        var inner = NewEffect<RecordingDelivery>();
        var payload = NewEffect<RecordingPayload>();
        outer.Add(payload);
        outer.Add(inner);

        outer.Report(new AbilityContext { Target = NewObject(typeof(BoxCollider2D)).GetComponent<Collider2D>() });

        Assert.AreEqual(1, inner.Points.Count);
        Assert.AreEqual(1, payload.Calls);
    }
}
