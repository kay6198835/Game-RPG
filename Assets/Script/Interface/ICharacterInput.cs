using UnityEngine;

/// <summary>
/// The intent source of one character — player input or enemy AI. Weapons and abilities read aim
/// through it; damage receivers notify it of a hit. Implemented via CharacterInputBase.
/// </summary>
public interface ICharacterInput : IAimProvider
{
    bool IsTakeDamage { get; }
    /// <summary>Set once by the damage receiver on a lethal hit; states read it to enter their death state.</summary>
    bool IsDeath { get; }
    void OnTakeDamage(Vector2 attackPosition);
    void SetHitDirection(Vector2 attackPosition);
    void OnDeath();
}
