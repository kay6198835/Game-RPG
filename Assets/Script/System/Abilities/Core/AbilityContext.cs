using System;
using System.Collections.Generic;
using UnityEngine;
[Serializable]
public class AbilityContext
{
    public IAbilityOwner Caster;
    public Vector3 Origin;
    public Vector3 Forward;
    public int DirectionIndex;
    public Vector3 TargetPoint;
    public Vector3 RoomCenter;
    /// <summary>Radius asked for by the effect that spawns the next object; 0 keeps the size of its prefab.</summary>
    public float AreaRadius;

    public float HoldTime;
    public float HoldRatio;

    [NonSerialized] public AbilityInstance AbilityInstance;
    public AbilityDefinition AbilityDefinition;

    [NonSerialized] public IAbilityServices Services;
    [SerializeField] public EffectRecipient Recipient = EffectRecipient.Caster;

    /// <summary>
    /// The hurtbox collider a spawned object just hit. Set-then-invoke: the object that detects the hit
    /// assigns it (null when the collider carries no INegativeReceiver) immediately before invoking the
    /// callback. Effects get the interface they need from it themselves.
    /// </summary>
    [NonSerialized] public Collider2D Target;

    /// <summary>
    /// Finds component <typeparamref name="T"/> on the character that is the recipient: from the caster
    /// or from the hit collider, up to its <see cref="ICharacter"/> root, then down to the component.
    /// </summary>
    public bool TryGetRecipientComponent<T>(EffectRecipient recipient, out T component) where T : class
    {
        component = null;
        Component source = recipient == EffectRecipient.Target ? (Component)Target : Caster?.Transform;
        if (source == null) return false;
        // NEED CHECK: 2026-11-25 — the hurtbox GameObject carries both INegativeReceiver and IEffectReceiver
        // (EffectReceiver moved onto Core/Takedamage and Core/NegativeReciver), so a hit target is resolved
        // on the collider itself, like INegativeReceiver. Works for non-characters too (TrainingDummy).
        if (recipient == EffectRecipient.Target && source.TryGetComponent(out component)) return true;
        // Caster, or a capability that lives on another core component: character root → Core.
        ICharacter character = source.GetComponentInParent<ICharacter>();
        if (character == null) return false;
        character.Core.TryGetCapability(out component);
        return component != null;
    }
}

/// <summary>World-level services an ability needs. Character data is read from the characters themselves.</summary>
public interface IAbilityServices
{
    IObjectPoolService Pool { get; }
}

public sealed class AbilityServices : IAbilityServices
{
    public IObjectPoolService Pool { get; }

    public AbilityServices(IObjectPoolService pool)
    {
        Pool = pool;
    }
}

/// <summary>Which character an effect acts on. Caster = 0 so existing assets keep their behaviour.</summary>
public enum EffectRecipient
{
    Caster = 0,
    Target = 1
}
