using UnityEngine;

public interface IAimProvider
{
    Vector2 AimDirection { get; }
    int AimDirectionIndex { get; }
    /// <summary>World point the character is aiming at (mouse for the player, target for an enemy).</summary>
    Vector2 AimPoint { get; }
}
