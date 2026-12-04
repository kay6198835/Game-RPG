using System.Collections.Generic;
using NUnit.Framework;
using UIFlow;

// design/ux/status-effect-icons.md 4.2 ordering and overflow rules.
public class StatusStripModelTests
{
    private static StatusIconData Status(int id, StatusType type, float duration = 5f) => new(id, null, type, 10f, duration);

    [Test]
    public void None_And_ZeroDuration_Are_Hidden()
    {
        var model = new StatusStripModel(2, 5);
        model.Assign(new List<StatusIconData> { Status(1, StatusType.None), Status(2, StatusType.Slow, 0f), Status(3, StatusType.Haste, -1f) });
        Assert.AreEqual(0, model.GetIconCount(0));
        Assert.AreEqual(0, model.GetIconCount(1));
        Assert.AreEqual(0, model.GetOverflow(0) + model.GetOverflow(1));
    }

    [Test]
    public void TwoRows_DebuffsRowZero_BuffsRowOne_InInsertionOrder()
    {
        var model = new StatusStripModel(2, 5);
        model.Assign(new List<StatusIconData> { Status(1, StatusType.Haste), Status(2, StatusType.Slow), Status(3, StatusType.Might), Status(4, StatusType.Weaken) });
        Assert.AreEqual(2, model.GetIconCount(0));
        Assert.AreEqual(2, model.GetIconCount(1));
        Assert.AreEqual(2, model.GetIcon(0, 0).Id);
        Assert.AreEqual(4, model.GetIcon(0, 1).Id);
        Assert.AreEqual(1, model.GetIcon(1, 0).Id);
        Assert.AreEqual(3, model.GetIcon(1, 1).Id);
    }

    [Test]
    public void ExactlyCapacity_ShowsAll_NoChip()
    {
        var model = new StatusStripModel(2, 5);
        var list = new List<StatusIconData>();
        for (int i = 1; i <= 5; i++) list.Add(Status(i, StatusType.Slow));
        model.Assign(list);
        Assert.AreEqual(5, model.GetIconCount(0));
        Assert.AreEqual(0, model.GetOverflow(0));
    }

    [Test]
    public void Overflow_ShowsFourPlusN_PerRow_DebuffsNeverDisplacedByBuffs()
    {
        var model = new StatusStripModel(2, 5);
        var list = new List<StatusIconData>();
        for (int i = 1; i <= 6; i++) list.Add(Status(i, StatusType.Slow));
        for (int i = 11; i <= 17; i++) list.Add(Status(i, StatusType.Haste));
        model.Assign(list);
        Assert.AreEqual(4, model.GetIconCount(0));
        Assert.AreEqual(2, model.GetOverflow(0));
        Assert.IsFalse(model.GetOverflowIsBuff(0));
        Assert.AreEqual(4, model.GetIconCount(1));
        Assert.AreEqual(3, model.GetOverflow(1));
        Assert.IsTrue(model.GetOverflowIsBuff(1));
        Assert.AreEqual(1, model.GetIcon(0, 0).Id);
    }

    [Test]
    public void SingleRow_Enemy_FourShowsFour_FiveShowsThreePlusTwo()
    {
        var model = new StatusStripModel(1, 4);
        var list = new List<StatusIconData> { Status(1, StatusType.Haste), Status(2, StatusType.Slow), Status(3, StatusType.Might), Status(4, StatusType.Weaken) };
        model.Assign(list);
        Assert.AreEqual(4, model.GetIconCount(0));
        Assert.AreEqual(0, model.GetOverflow(0));
        Assert.AreEqual(2, model.GetIcon(0, 0).Id, "debuffs first");
        Assert.AreEqual(4, model.GetIcon(0, 1).Id);

        list.Add(Status(5, StatusType.IronSkin));
        model.Assign(list);
        Assert.AreEqual(3, model.GetIconCount(0));
        Assert.AreEqual(2, model.GetOverflow(0));
        Assert.IsTrue(model.GetOverflowIsBuff(0));
    }

    [Test]
    public void Refresh_KeepsOrder()
    {
        var model = new StatusStripModel(2, 5);
        var list = new List<StatusIconData> { Status(1, StatusType.Slow), Status(2, StatusType.Weaken) };
        model.Assign(list);
        list[0] = new StatusIconData(1, null, StatusType.Slow, 99f, 5f);
        model.Assign(list);
        Assert.AreEqual(1, model.GetIcon(0, 0).Id);
        Assert.AreEqual(99f, model.GetIcon(0, 0).EndTime);
    }
}
