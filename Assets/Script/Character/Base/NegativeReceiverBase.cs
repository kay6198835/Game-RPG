using UnityEngine;

/// <summary>
/// Shared damage pipeline of a character's hurtbox. The flow is fixed here — mitigate, reduce HP,
/// notify input, then a subclass hook — so both sides apply their rules in the same order.
/// </summary>

[RequireComponent(typeof(BoxCollider2D))]
public abstract class NegativeReceiverBase<TCore> : CoreComponentBase<TCore>, INegativeReceiver<TCore> where TCore : CoreBase
{
    // Defense that halves the damage (design/balance/combat-balance-2026-07-07.md).
    private const float DEFENSE_SCALE = 100f;

    protected IVitalComponent<TCore> vital;
    protected IStatService stats;
    protected ICharacterInput input;
    protected IMovement<TCore> movement;
    protected BoxCollider2D hurtbox;

    protected override void Start()
    {
        base.Start();
        Core.TryGetCapability(out vital);
        Core.TryGetCapability(out stats);
        Core.TryGetCapability(out input);
        Core.TryGetCapability(out movement);
        hurtbox = GetComponent<BoxCollider2D>();
    }

    public override void ReloadComponent()
    {
        base.ReloadComponent();
        InvicisibleHurtbox(false);
    }

    public void TakeDamage(float amountDamage, Vector2 attackPosition)
    {
        // NEED CHECK: new 2026-11-04 — a dead character ignores further hits, and a hit whose damage is
        // >= current HP sends the character to its death state from whatever state it is in. Before, death was
        // only noticed by the basic state while the 0.1 s take-damage flag was up, so a lethal hit landing during
        // the take-damage animation left the character alive at 0 HP (inbox NOTE-20261101-2).
        float currentHP = vital.GetCurrentStatValue(VitalStatType.HP);
        if (currentHP <= 0) return;
        float finalDamage = Mitigate(amountDamage);
        if (finalDamage <= 0) return;
        // Before the reduction: a lethal hit raises OnDeath from inside it.
        input?.SetHitDirection(attackPosition);
        vital.Reduction(VitalStatType.HP, finalDamage);
        OnHit(attackPosition);
        if (vital.GetCurrentStatValue(VitalStatType.HP) <= 0)
        {
            InvicisibleHurtbox(true);
            return;
        }
        input?.OnTakeDamage(attackPosition);
        OnDamaged(finalDamage, attackPosition);

    }
    public virtual void InvicisibleHurtbox(bool isInvis) => hurtbox.enabled = !isInvis;
    /// <summary>
    /// Final damage of a hit. <paramref name="amountDamage"/> is the raw damage, crit already applied by the
    /// attacker; <paramref name="defenseType"/> is the stat that reduces it: damage × 100 / (100 + defense).
    /// </summary>
    // NEED CHECK: 2026-12-23 (owner) — moved up from EntityNegativeReciver.DamageCalculate(), so the player is
    // mitigated by the same formula as enemies (the player used to take raw damage).
    protected virtual float Mitigate(float amountDamage, StatType defenseType = StatType.Defense)
    {
        float defense = Mathf.Max(0f, stats.GetStatValue(defenseType));
        return Mathf.Max(0f, amountDamage * DEFENSE_SCALE / (DEFENSE_SCALE + defense));
    }

    /// <summary>Runs on every hit that reduced HP, the lethal one included; a lethal hit skips OnDamaged.</summary>
    protected virtual void OnHit(Vector2 attackPosition)
    {
    }

    /// <summary>Side effects after HP was reduced (UI, knockback…).</summary>
    protected virtual void OnDamaged(float finalDamage, Vector2 attackPosition)
    {
        var attackDirection = ((Vector2)transform.position - attackPosition).normalized;
        movement?.ApplyKnockback(attackDirection, GameConstants.SettingStats.TAKE_DAMAGE_FLAG_DURATION);
    }
}
