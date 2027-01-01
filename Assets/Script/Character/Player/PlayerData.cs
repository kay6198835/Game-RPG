using UnityEngine;

// Stats, ability bindings and the default weapon live on CharacterData, shared with EntityData.
[CreateAssetMenu(fileName = "newPLayerData", menuName = "Data/PLayer Data/Base Data")]
public class PlayerData : CharacterData
{
    [Header("Class Preview")]
    [SerializeField, TextArea(2, 5)] private string description;
    [SerializeField, TextArea(2, 4)] private string tip;
    public string Description => description;
    public string Tip => tip;

    [Header("Ability Scaling (per INT above the class base)")]
    [Tooltip("Ability haste per point. Cooldown x 100 / (100 + haste).")]
    [SerializeField, Range(0f, 10f)] private float hastePerInt;
    [Tooltip("Percent added to the Mana cost of every ability per point.")]
    [SerializeField, Range(0f, 20f)] private float manaCostPercentPerInt;
    public float HastePerInt => hastePerInt;
    public float ManaCostPercentPerInt => manaCostPercentPerInt;

    // NEED CHECK: 2026-11-09 (stat split) — ResetData() (wrote `stats.Level = 1` into the shared asset) removed:
    // it had no caller, and the profile asset is read-only data now.
}
