using System.Collections.Generic;
using NUnit.Framework;
using UIFlow;
using UnityEngine;

// Hotbar cost label: one number per cost, hidden when free, a warning colour when the player cannot pay.
public class SkillHotbarCostTests
{
    private readonly List<Object> _created = new();
    private SkillHotbar _hotbar;

    [SetUp]
    public void SetUp()
    {
        var go = new GameObject("Hotbar");
        _created.Add(go);
        _hotbar = go.AddComponent<SkillHotbar>();
    }

    [TearDown]
    public void TearDown() => TestSupport.DestroyAll(_created);

    private string Format(params SkillCostData[] costs) => _hotbar.FormatCosts(costs);

    [Test]
    public void NoCost_ShowsNothing() => Assert.AreEqual(string.Empty, Format());

    [Test]
    public void TwoCostTypes_ShowBothInTheirOwnColour()
    {
        string mana = Format(new SkillCostData(VitalStatType.Mana, 20f, true));
        string hp = Format(new SkillCostData(VitalStatType.HP, 10f, true));

        StringAssert.Contains(">20<", mana);
        StringAssert.Contains(">10<", hp);
        Assert.AreNotEqual(mana.Replace("20", ""), hp.Replace("10", ""));
        Assert.AreEqual($"{mana} {hp}", Format(
            new SkillCostData(VitalStatType.Mana, 20f, true), new SkillCostData(VitalStatType.HP, 10f, true)));
    }

    [Test]
    public void UnaffordableCost_KeepsTheNumberButChangesColour()
    {
        string canPay = Format(new SkillCostData(VitalStatType.Mana, 8f, true));
        string cannotPay = Format(new SkillCostData(VitalStatType.Mana, 8f, false));

        StringAssert.Contains(">8<", cannotPay);
        Assert.AreNotEqual(canPay, cannotPay);
    }
}
