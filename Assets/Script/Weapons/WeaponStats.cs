using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public abstract class WeaponStats : ScriptableObject
{
    [field: SerializeField] public LayerMask LayerMask { get; protected set; }

    [field: SerializeField]
    [field: FormerlySerializedAs("<AttackState>k__BackingField")]
    public List<AttackSO> AttackStages { get; protected set; } = new List<AttackSO>();

    public abstract WeaponType Type { get; }

    /// <summary>Stat added to the stage damage of every basic attack.</summary>
    [field: SerializeField] public StatType DamageStat { get; protected set; } = StatType.PhysicalDamage;

    public int StageCount => AttackStages == null ? 0 : AttackStages.Count;

    public AttackSO GetStage(int index) => AttackStages[index];

    [field: Header("Combo Recovery")]
    [field: Tooltip("Seconds to wait after the last stage before a new chain, before stats. 0 = no wait.")]
    [field: SerializeField, Min(0f)] public float ComboRecovery { get; protected set; }

    public float GetComboRecovery(float reduction) =>
        Mathf.Max(GameConstants.SettingStats.COMBO_RECOVERY_MIN, ComboRecovery - reduction);

    // FormerlySerializedAs giữ dữ liệu đã author khi property đổi tên `modifiers` -> `StatModifiers`
    // (2026-08-21). Khóa cũ là dạng backing-field của auto-property, không phải "modifiers" trần.
    [field: SerializeField]
    [field: FormerlySerializedAs("<modifiers>k__BackingField")]
    public StatModifierGroup StatModifiers { get; protected set; }
}
