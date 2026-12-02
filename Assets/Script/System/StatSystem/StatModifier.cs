using System;
using UnityEngine;

/// <summary>
/// Thứ tự áp dụng: Flat → PercentAdd (cộng dồn rồi nhân 1 lần) → PercentMult (nhân riêng từng cái).
/// Giá trị enum cũng chính là Order.
/// </summary>
[System.Serializable]
public enum ModifierType
{
    Flat = 100,  // +20 Damage
    PercentAdd = 200,  // +10% (0.10f) — các PercentAdd cộng dồn với nhau trước khi nhân
    PercentMult = 300,  // x(1+15%) — nhân riêng, dùng cho buff đặc biệt
}

/// <summary>
/// Một bonus gắn vào Stat. Đóng hai vai:
/// - Authored: targetStat / type / value serialize được -> author trực tiếp trong Inspector
///   (StatModifierGroup: trang bị, buff, thẻ nâng cấp — class thuần nhúng trong WeaponStats,
///    KHÔNG phải ScriptableObject; xem ADR-0001).
/// - Runtime: Source đóng dấu lúc apply, KHÔNG serialize, dùng để gỡ hàng loạt theo nguồn.
///
/// Asset là dữ liệu dùng chung, nên KHÔNG gắn thẳng instance authored vào Stat:
/// luôn đi qua WithSource() để nhân bản rồi mới đóng dấu nguồn.
/// </summary>
[System.Serializable]
public sealed class StatModifier
{    public const float MinValue = 0.1f;
    public const float MaxValue = 999f;
    [NonSerialized] public object source;

    /// <summary>Chỉ số mà modifier này gắn vào.</summary>
    public StatType TargetStatType ;
    public ModifierType Type;
    public StatImpactType ImpactType;
    /// <summary>Magnitude, never negative. Use <see cref="ImpactType"/> for the sign.</summary>
    [SerializeField, Range(MinValue, MaxValue)]
    public float Value;
    public int Order => (int)Type;

    /// <summary>Nguồn tạo ra modifier (item, buff, passive...); StatsSO gỡ theo nguồn bằng ReferenceEquals.</summary>
    public object Source;

    public StatModifier() { }   // Unity deserialization
    public StatModifier(StatType targetStat, float value, ModifierType type, StatImpactType impactType, object source = null)
    {
        TargetStatType = targetStat;
        Value = Mathf.Clamp(Math.Abs(value), MinValue, MaxValue);
        Type = type;
        ImpactType = impactType;
        Source = source;
    }
    public void SetType(ModifierType updateType) => Type = updateType;
    /// <summary>Bản sao cùng dữ liệu nhưng đóng dấu nguồn mới (dùng khi apply một asset dùng chung).</summary>
    public StatModifier WithSource(object newSource) => new StatModifier(TargetStatType, Value, Type, ImpactType, newSource);
}