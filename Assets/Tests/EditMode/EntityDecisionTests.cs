using NUnit.Framework;

// EntityDecision: flags to behavior, and the distances at which an enemy leaves the attack range.
public class EntityDecisionTests
{
    private const float Buffer = 0.25f;

    private static EntityFlags Flags(float distance, float min, float max, bool ready, bool obstacle = false,
        bool blocked = false, EntityBehavior current = EntityBehavior.Patrol)
    {
        bool holding = EntityDecision.IsHolding(current);
        float buffer = holding ? Buffer : 0f;
        return new EntityFlags
        {
            hasTarget = true,
            isAttackReady = ready,
            hasObstacle = obstacle,
            isBlocked = holding ? blocked : obstacle,
            isTooFar = distance > EntityDecision.ChaseDistance(max, buffer),
            isTooClose = distance < EntityDecision.FleeDistance(min, buffer),
        };
    }

    // RangedCaster: Min 3, Max 6.1.
    private static EntityBehavior Caster(EntityBehavior current, float distance, bool ready, bool obstacle = false, bool blocked = false)
    {
        return EntityDecision.Choose(current, Flags(distance, 3f, 6.1f, ready, obstacle, blocked, current));
    }

    [Test]
    public void NoTarget_Patrols()
    {
        EntityFlags flags = Flags(4f, 3f, 6.1f, true);
        flags.hasTarget = false;
        Assert.AreEqual(EntityBehavior.Patrol, EntityDecision.Choose(EntityBehavior.Attack, flags));
    }

    [TestCase(1f, true, EntityBehavior.Attack)]
    [TestCase(1f, false, EntityBehavior.Flee)]
    [TestCase(3f, false, EntityBehavior.Wait)]
    [TestCase(4f, true, EntityBehavior.Attack)]
    [TestCase(4f, false, EntityBehavior.Wait)]
    [TestCase(6.1f, true, EntityBehavior.Attack)]
    [TestCase(6.2f, true, EntityBehavior.Chase)]
    public void JustLocked_UsesExactRange(float distance, bool ready, EntityBehavior expected)
    {
        Assert.AreEqual(expected, Caster(EntityBehavior.Patrol, distance, ready));
    }

    [TestCase(6.3f, EntityBehavior.Wait)]
    [TestCase(6.4f, EntityBehavior.Chase)]
    [TestCase(2.8f, EntityBehavior.Wait)]
    [TestCase(2.7f, EntityBehavior.Flee)]
    public void Waiting_LeavesOnlyPastTheBuffer(float distance, EntityBehavior expected)
    {
        Assert.AreEqual(expected, Caster(EntityBehavior.Wait, distance, false));
    }

    [TestCase(6.2f, false, EntityBehavior.Chase)]
    [TestCase(6.1f, false, EntityBehavior.Wait)]
    [TestCase(6.1f, true, EntityBehavior.Attack)]
    public void Chasing_StopsAtMaxRange(float distance, bool ready, EntityBehavior expected)
    {
        Assert.AreEqual(expected, Caster(EntityBehavior.Chase, distance, ready));
    }

    [TestCase(2.9f, false, EntityBehavior.Flee)]
    [TestCase(3f, false, EntityBehavior.Wait)]
    [TestCase(2f, true, EntityBehavior.Attack)]
    public void Fleeing_StopsAtMinRangeOrWhenReady(float distance, bool ready, EntityBehavior expected)
    {
        Assert.AreEqual(expected, Caster(EntityBehavior.Flee, distance, ready));
    }

    [TestCase(true)]
    [TestCase(false)]
    public void Obstacle_ChasesEvenInRange(bool ready)
    {
        Assert.AreEqual(EntityBehavior.Chase, Caster(EntityBehavior.Patrol, 4f, ready, obstacle: true));
        Assert.AreEqual(EntityBehavior.Chase, Caster(EntityBehavior.Wait, 4f, ready, obstacle: true, blocked: true));
    }

    [Test]
    public void ObstacleForAMoment_WaitsInsteadOfAttackingOrChasing()
    {
        Assert.AreEqual(EntityBehavior.Wait, Caster(EntityBehavior.Wait, 4f, true, obstacle: true));
    }

    [Test]
    public void Fleeing_IgnoresObstacleUntilReady()
    {
        Assert.AreEqual(EntityBehavior.Flee, Caster(EntityBehavior.Flee, 2f, false, obstacle: true));
        Assert.AreEqual(EntityBehavior.Chase, Caster(EntityBehavior.Flee, 2f, true, obstacle: true));
    }

    // Assasin has MinRange 0; FastSwarm's 0.2 is smaller than the buffer.
    [TestCase(0f, 0.01f, EntityBehavior.Wait)]
    [TestCase(0.2f, 0.11f, EntityBehavior.Wait)]
    [TestCase(0.2f, 0.09f, EntityBehavior.Flee)]
    public void SmallMinRange_KeepsAFleeDistance(float min, float distance, EntityBehavior expected)
    {
        EntityFlags flags = Flags(distance, min, 1.3f, false, current: EntityBehavior.Wait);
        Assert.AreEqual(expected, EntityDecision.Choose(EntityBehavior.Wait, flags));
    }
}
