using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// BossAnalyz: the priority list (BossDecision), the choice of the skill (BossSkillRotation), the HP floor before the phase change and the lich data it reads.
public class BossDecisionTests
{
    private const string LichDataPath = "Assets/SO/Enemy/Role/Lich/LichBossData.asset";

    private readonly List<Object> created = new List<Object>();

    [TearDown]
    public void TearDown() => TestSupport.DestroyAll(created);

    // Nothing ready, player inside the attack range with a clear line.
    private static BossSituation Situation(float distance = 5f)
    {
        return new BossSituation
        {
            Distance = distance,
            HasClearLine = true,
            SkillCount = 3,
            ReadySkillsForSummon = 2,
            TeleportTriggerDistance = 2f,
            AttackRange = 7f,
            RangeHoldZone = 0.5f,
        };
    }

    private static BossSituation AllReady(float distance = 5f)
    {
        BossSituation s = Situation(distance);
        s.IsSummonReady = true;
        s.ReadySkillCount = 3;
        s.HasSkillInReach = true;
        s.IsSkillIntervalOver = true;
        s.IsTeleportReady = true;
        s.IsAttackReady = true;
        return s;
    }

    [TestCase(1f)]
    [TestCase(5f)]
    [TestCase(20f)]
    public void AllReady_SummonsAtAnyDistance(float distance)
    {
        Assert.AreEqual(BossAction.Summon, BossDecision.Choose(AllReady(distance)));
    }

    [TestCase(3, BossAction.Summon)]
    [TestCase(2, BossAction.Summon)]
    [TestCase(1, BossAction.Attack)]
    [TestCase(0, BossAction.Attack)]
    public void Summon_NeedsTwoOfThreeSkillsReady(int readySkills, BossAction expected)
    {
        BossSituation s = AllReady();
        s.ReadySkillCount = readySkills;
        Assert.AreEqual(expected, BossDecision.Choose(s));
    }

    [Test]
    public void Summon_WithFewerSkillsThanRequired_NeedsAllOfThem()
    {
        BossSituation s = AllReady();
        s.SkillCount = 1;
        s.ReadySkillCount = 1;
        Assert.AreEqual(BossAction.Summon, BossDecision.Choose(s));
    }

    [Test]
    public void SummonReady_IntervalRunning_AttacksInstead()
    {
        BossSituation s = AllReady();
        s.IsSkillIntervalOver = false;
        Assert.AreEqual(BossAction.Attack, BossDecision.Choose(s));
    }

    [TestCase(1.99f, true, BossAction.Teleport)]
    [TestCase(1.99f, false, BossAction.Skill)]
    [TestCase(2f, true, BossAction.Skill)]
    public void Teleport_OnlyWhenTooCloseAndReady(float distance, bool teleportReady, BossAction expected)
    {
        BossSituation s = AllReady(distance);
        s.IsSummonReady = false;
        s.IsTeleportReady = teleportReady;
        Assert.AreEqual(expected, BossDecision.Choose(s));
    }

    [Test]
    public void Skill_NoneForThisDistance_AttacksInstead()
    {
        BossSituation s = AllReady();
        s.IsSummonReady = false;
        s.HasSkillInReach = false;
        Assert.AreEqual(BossAction.Attack, BossDecision.Choose(s));
    }

    [Test]
    public void SavingForSummon_AttacksInsteadOfASkill()
    {
        BossSituation s = AllReady();
        s.IsSummonReady = false;
        s.IsSavingForSummon = true;
        Assert.AreEqual(BossAction.Attack, BossDecision.Choose(s));
    }

    [Test]
    public void Rotation_SavesManaForTheSkillWhoseTurnItIs()
    {
        AbilityDefinition expensive = Create<AbilityDefinition>(), cheap = Create<AbilityDefinition>();
        expensive.Costs = new List<StatCost> { new StatCost { value = 100f, statType = VitalStatType.Mana } };
        cheap.Costs = new List<StatCost> { new StatCost { value = 35f, statType = VitalStatType.Mana } };
        var skills = new List<BossSkill> { new BossSkill(expensive), new BossSkill(cheap) };
        BossAbilityHolder holder = NewHolder(skills);
        var vital = new FakeVital { Mana = 50f };
        TestSupport.SetField(holder, "vital", vital);
        var rotation = new BossSkillRotation();

        Assert.IsNull(rotation.Pick(skills, 5f, 7f, holder, out int ready), "the cheap skill must not spend the mana");
        Assert.AreEqual(1, ready);
        vital.Mana = 100f;
        Assert.AreSame(expensive, rotation.Pick(skills, 5f, 7f, holder, out _));
        rotation.MarkUsed(skills, expensive);
        vital.Mana = 50f;
        Assert.AreSame(cheap, rotation.Pick(skills, 5f, 7f, holder, out _));
    }

    [TestCase(0f, 3f, 2.99f, true)]
    [TestCase(0f, 3f, 3f, false)]
    [TestCase(3f, 0f, 2.99f, false)]
    [TestCase(3f, 0f, 3f, true)]
    [TestCase(3f, 0f, 7f, true)]
    [TestCase(3f, 0f, 7.01f, false)]
    [TestCase(0f, 20f, 15f, true)]
    public void BossSkill_InReach_BetweenMinAndMax(float min, float max, float distance, bool expected)
    {
        Assert.AreEqual(expected, new BossSkill(null, min, max).IsInReach(distance, 7f));
    }

    [Test]
    public void Rotation_UsesEverySkillOnce_ThenTheOldest()
    {
        AbilityDefinition a = Create<AbilityDefinition>(), b = Create<AbilityDefinition>(), close = Create<AbilityDefinition>();
        var skills = new List<BossSkill> { new BossSkill(close, 0f, 3f), new BossSkill(a, 3f), new BossSkill(b, 3f) };
        BossAbilityHolder holder = NewHolder(skills);
        var rotation = new BossSkillRotation();

        Assert.AreSame(a, rotation.Pick(skills, 5f, 7f, holder, out int ready));
        Assert.AreEqual(3, ready, "the count ignores the distance");
        rotation.MarkUsed(skills, a);
        Assert.AreSame(close, rotation.Pick(skills, 1f, 7f, holder, out _));
        rotation.MarkUsed(skills, close);
        Assert.AreSame(b, rotation.Pick(skills, 5f, 7f, holder, out _), "the close skill must not take b's turn");
        rotation.MarkUsed(skills, b);
        Assert.AreSame(a, rotation.Pick(skills, 5f, 7f, holder, out _));
        Assert.IsNull(rotation.Pick(skills, 20f, 7f, holder, out _));
    }

    [Test]
    public void Skill_BehindWallInRange_IsStillCast()
    {
        BossSituation s = AllReady();
        s.IsSummonReady = false;
        s.HasClearLine = false;
        Assert.AreEqual(BossAction.Skill, BossDecision.Choose(s));
    }

    [Test]
    public void Skill_IntervalRunning_AttacksInstead()
    {
        BossSituation s = AllReady();
        s.IsSummonReady = false;
        s.IsSkillIntervalOver = false;
        Assert.AreEqual(BossAction.Attack, BossDecision.Choose(s));
    }

    [Test]
    public void Attack_BehindWall_ApproachesInstead()
    {
        BossSituation s = Situation();
        s.IsAttackReady = true;
        s.HasClearLine = false;
        Assert.AreEqual(BossAction.Approach, BossDecision.Choose(s));
    }

    [TestCase(1f, BossAction.Retreat)]
    [TestCase(6.49f, BossAction.Retreat)]
    [TestCase(6.5f, BossAction.Stand)]
    [TestCase(7f, BossAction.Stand)]
    [TestCase(7.01f, BossAction.Approach)]
    public void NothingReady_KeepsDistance(float distance, BossAction expected)
    {
        Assert.AreEqual(expected, BossDecision.Choose(Situation(distance)));
    }

    [TestCase(1000f, 100f, 770f, 100f)]
    [TestCase(800f, 100f, 770f, 30f)]
    [TestCase(770f, 100f, 770f, 0f)]
    [TestCase(700f, 100f, 770f, 0f)]
    [TestCase(80f, 100f, 0f, 80f)]
    public void LimitToFloor_NeverGoesBelowTheFloor(float current, float amount, float floor, float expected)
    {
        Assert.AreEqual(expected, BossVitalStats.LimitToFloor(current, amount, floor), 0.001f);
    }

    [Test]
    public void LichData_EveryPhaseHasItsSummonAndSkills()
    {
        BossData phase1 = TestSupport.LoadAsset<BossData>(LichDataPath);
        Assert.IsNotNull(phase1.NextPhaseData, "the lich has no phase 2 data");
        CollectionAssert.AreEqual(new[] { "Lich Clone", "Lich Rune Slow", "Lich Rune Drain", "Lich Blast", "Lich Wave Projectile" }, SkillNames(phase1));
        CollectionAssert.AreEqual(new[] { "Lich Clone", "Lich Meteor", "Lich Rune Slow Drain", "Lich Blast", "Lich Wave Projectile" }, SkillNames(phase1.NextPhaseData));
        Assert.AreEqual("Lich Summon", phase1.Summon.name);
        Assert.AreEqual("Lich Summon", phase1.NextPhaseData.Summon.name);
        foreach (BossData data in new[] { phase1, phase1.NextPhaseData })
        {
            foreach (BossSkill skill in data.Skills)
            {
                bool isClose = skill.Ability.name == "Lich Clone";
                Assert.AreEqual(isClose, skill.IsInReach(2.99f, 7f), skill.Ability.name);
                Assert.AreEqual(!isClose, skill.IsInReach(3f, 7f), skill.Ability.name);
            }
        }
    }

    [Test]
    public void AbilityHolder_EquipsMoreSkillsThanThePlayerHasSlots()
    {
        BossData data = Create<BossData>();
        AbilityDefinition summon = Create<AbilityDefinition>();
        var skills = new List<AbilityDefinition>();
        for (int i = 0; i < 6; i++) skills.Add(Create<AbilityDefinition>());
        TestSupport.SetField(data, "summon", summon);
        TestSupport.SetField(data, "skills", skills.ConvertAll(skill => new BossSkill(skill)));

        BossAbilityHolder holder = NewHolder(data);
        holder.SetAbility();

        Assert.IsTrue(holder.IsReady(summon));
        foreach (AbilityDefinition skill in skills) Assert.IsTrue(holder.IsReady(skill));
        Assert.IsFalse(holder.IsReady(Create<AbilityDefinition>()), "an ability the boss does not have");
        Assert.IsFalse(holder.IsReady(null), "an empty entry");
    }

    [Test]
    public void AbilityHolder_EmptyOrRepeatedEntries_AreEquippedOnce()
    {
        BossData data = Create<BossData>();
        AbilityDefinition skill = Create<AbilityDefinition>();
        TestSupport.SetField(data, "skills", new List<BossSkill> { new BossSkill(skill), new BossSkill(null), new BossSkill(skill) });

        BossAbilityHolder holder = NewHolder(data);
        holder.SetAbility();

        Assert.AreEqual(1, TestSupport.GetField<List<AbilityInstance>>(holder, "_abilities").Count);
    }

    private BossAbilityHolder NewHolder(List<BossSkill> skills)
    {
        BossData data = Create<BossData>();
        TestSupport.SetField(data, "skills", skills);
        BossAbilityHolder holder = NewHolder(data);
        holder.SetAbility();
        return holder;
    }

    // Edit mode runs no Awake, so the references it would find are set here.
    private BossAbilityHolder NewHolder(BossData data)
    {
        var root = new GameObject("Boss");
        created.Add(root);
        Boss boss = root.AddComponent<Boss>();
        TestSupport.SetField(boss, "data", data);
        var child = new GameObject("Core");
        child.transform.SetParent(root.transform);
        BossCore core = child.AddComponent<BossCore>();
        BossAbilityHolder holder = child.AddComponent<BossAbilityHolder>();
        holder.Core = core;
        return holder;
    }

    private class FakeVital : IVitalComponent<BossCore>
    {
        public float Mana;
        public event System.Action<VitalStatType> CurrentStatsChanged { add { } remove { } }
        public float GetCurrentStatValue(VitalStatType vitalStatType) => Mana;
        public void Recovery(VitalStatType vitalStatType, float amount) => Mana += amount;
        public void Reduction(VitalStatType vitalStatType, float amount) => Mana -= amount;
        public void ResetVital() { }
    }

    private T Create<T>() where T : ScriptableObject
    {
        T asset = ScriptableObject.CreateInstance<T>();
        created.Add(asset);
        return asset;
    }

    private static List<string> SkillNames(BossData data)
    {
        var names = new List<string>();
        foreach (BossSkill skill in data.Skills) names.Add(skill.Ability != null ? skill.Ability.name : null);
        return names;
    }
}
