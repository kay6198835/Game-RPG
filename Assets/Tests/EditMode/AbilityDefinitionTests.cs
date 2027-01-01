using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// AbilityDefinition.TryStart (the single condition + cost gate since 2a83469) and GetCostValues.
// Added 2026-11-20 (coverage review). Synthetic definitions only; destroyed in TearDown.
public class AbilityDefinitionTests
{
    private readonly List<Object> _created = new();

    private sealed class FakeCaster : IAbilityOwner
    {
        public float Hp;
        public float Mana;
        public float AbilityHaste { get; set; }
        public float ManaCostIncrease { get; set; }
        public Transform Transform => null;
        public float GetCurrentStatValue(VitalStatType statType) => statType == VitalStatType.HP ? Hp : statType == VitalStatType.Mana ? Mana : 0f;
        public float GetCurrentStatValue(StatType statType) => 0f;
        public void PayCost(VitalStatType statType, float amount) { }
        public Vector2 DirectorForward() => Vector2.right;
        public int DirectorForwardIndex() => 0;
        public Vector2 TargetPosition() => Vector2.zero;
        public Vector2 RoomCenter() => Vector2.zero;
    }

    private sealed class SpawnPositionProbe : SpawnSummonEffect
    {
        public Vector2 PositionFor(SpawnPositionType type, AbilityContext context)
        {
            PositionType = type;
            return SpawnPos(context);
        }
    }

    [TearDown]
    public void TearDown() => TestSupport.DestroyAll(_created);

    private AbilityDefinition NewAbility(params (VitalStatType type, float value)[] costs)
    {
        AbilityDefinition ability = ScriptableObject.CreateInstance<AbilityDefinition>();
        _created.Add(ability);
        foreach (var (type, value) in costs) ability.Costs.Add(new StatCost { statType = type, value = value });
        return ability;
    }

    private static AbilityContext Context(float hp, float mana) => new AbilityContext { Caster = new FakeCaster { Hp = hp, Mana = mana } };

    [Test]
    public void SpawnPos_CenterRoom_UsesTheRoomCentreNotTheTarget()
    {
        SpawnPositionProbe effect = ScriptableObject.CreateInstance<SpawnPositionProbe>();
        _created.Add(effect);
        var context = new AbilityContext { Origin = Vector3.one, TargetPoint = Vector3.right, RoomCenter = new Vector3(30f, -60f) };

        Assert.AreEqual(new Vector2(30f, -60f), effect.PositionFor(SpawnPositionType.CenterRoom, context));
        Assert.AreEqual(Vector2.right, effect.PositionFor(SpawnPositionType.Target, context));
    }

    [Test]
    public void Scaling_NoBonus_KeepsTheAuthoredCostAndCooldown()
    {
        AbilityDefinition ability = NewAbility((VitalStatType.Mana, 8f));
        ability.Cooldown = 0.6f;
        var caster = new FakeCaster();

        Assert.AreEqual(8f, AbilityDefinition.GetCost(ability.Costs[0], caster), 0.0001f);
        Assert.AreEqual(0.6f, ability.GetCooldown(caster), 0.0001f);
    }

    [Test]
    public void Scaling_WithBonus_CostsMoreManaAndCoolsDownFaster()
    {
        AbilityDefinition ability = NewAbility((VitalStatType.Mana, 8f));
        ability.Cooldown = 0.6f;
        var caster = new FakeCaster { AbilityHaste = 25.5f, ManaCostIncrease = 51f };

        Assert.AreEqual(12f, AbilityDefinition.GetCost(ability.Costs[0], caster), 0.0001f);
        Assert.AreEqual(0.478f, ability.GetCooldown(caster), 0.001f);
    }

    [Test]
    public void Scaling_LeavesHpAndFreeCostsAlone()
    {
        AbilityDefinition ability = NewAbility((VitalStatType.HP, 50f), (VitalStatType.Mana, 0f));
        var caster = new FakeCaster { ManaCostIncrease = 51f };

        Assert.AreEqual(50f, AbilityDefinition.GetCost(ability.Costs[0], caster), 0.0001f);
        Assert.AreEqual(0f, AbilityDefinition.GetCost(ability.Costs[1], caster), 0.0001f);
    }

    [Test]
    public void TryStart_UsesTheScaledManaCost()
    {
        AbilityDefinition ability = NewAbility((VitalStatType.Mana, 8f));

        Assert.IsFalse(ability.TryStart(new AbilityContext { Caster = new FakeCaster { Mana = 11f, ManaCostIncrease = 51f } }));
        Assert.IsTrue(ability.TryStart(new AbilityContext { Caster = new FakeCaster { Mana = 12f, ManaCostIncrease = 51f } }));
    }

    [Test]
    public void TryStart_NoCostNoCondition_AlwaysStarts()
    {
        Assert.IsTrue(NewAbility().TryStart(Context(0f, 0f)));
    }

    [Test]
    public void TryStart_ManaCostAffordable_Starts()
    {
        Assert.IsTrue(NewAbility((VitalStatType.Mana, 15f)).TryStart(Context(100f, 15f)), "exactly enough Mana was refused");
    }

    [Test]
    public void TryStart_ManaCostTooHigh_IsRefused()
    {
        Assert.IsFalse(NewAbility((VitalStatType.Mana, 15f)).TryStart(Context(100f, 14.9f)));
    }

    [Test]
    public void TryStart_HpCostTooHigh_IsRefused()
    {
        // Avatar of Light pays HP; the gate is generic over the stat type (BUG-076 fix).
        Assert.IsFalse(NewAbility((VitalStatType.HP, 40f), (VitalStatType.Mana, 50f)).TryStart(Context(39f, 100f)));
    }

    [Test]
    public void TryStart_OneOfTwoCostsUnaffordable_IsRefused()
    {
        Assert.IsFalse(NewAbility((VitalStatType.HP, 40f), (VitalStatType.Mana, 50f)).TryStart(Context(100f, 49f)));
        Assert.IsTrue(NewAbility((VitalStatType.HP, 40f), (VitalStatType.Mana, 50f)).TryStart(Context(100f, 50f)));
    }

    [Test]
    public void TryStart_NullCostOrConditionEntry_IsSkipped()
    {
        AbilityDefinition ability = NewAbility((VitalStatType.Mana, 5f));
        ability.Costs.Add(null);
        ability.Conditions.Add(null);

        Assert.DoesNotThrow(() => ability.TryStart(Context(100f, 100f)));
        Assert.IsTrue(ability.TryStart(Context(100f, 100f)));
    }

    [Test]
    public void GetCostValues_ReturnsTheCostOfThatStatOrZero()
    {
        AbilityDefinition ability = NewAbility((VitalStatType.HP, 40f), (VitalStatType.Mana, 50f));

        Assert.AreEqual(40f, ability.GetCostValues(VitalStatType.HP), 0.0001f);
        Assert.AreEqual(50f, ability.GetCostValues(VitalStatType.Mana), 0.0001f);
        Assert.AreEqual(0f, NewAbility().GetCostValues(VitalStatType.Mana), 0.0001f);
    }

    [Test]
    public void NewDefinition_HasNonNullListsAndAPositiveCooldown()
    {
        AbilityDefinition ability = NewAbility();

        Assert.IsNotNull(ability.Costs);
        Assert.IsNotNull(ability.Conditions);
        Assert.IsNotNull(ability.Effects);
        Assert.Greater(ability.Cooldown, 0f);
    }
}
