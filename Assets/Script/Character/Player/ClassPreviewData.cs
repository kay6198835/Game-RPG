using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// What the class preview panel shows for one Champion pedestal. Holds only the preview art and clips; every
/// text, stat and ability is read from the class's own PlayerData, so the preview cannot drift from what is applied.
/// Clips must follow the UIClipPlayer contract (m_Sprite of the SpriteRenderer on the Animator's own object).
/// </summary>
[CreateAssetMenu(fileName = "newClassPreview", menuName = "Data/PLayer Data/Class Preview")]
public class ClassPreviewData : ScriptableObject
{
    [Header("Class")]
    [SerializeField] private PlayerData classData;

    [Header("Preview art")]
    [Tooltip("Shown while a clip is missing.")]
    [SerializeField] private Sprite previewSprite;
    [SerializeField] private AnimationClip attackClip;
    [SerializeField] private List<AbilityClip> abilityClips = new List<AbilityClip>();

    public PlayerData ClassData => classData;
    public Sprite PreviewSprite => previewSprite;
    public AnimationClip AttackClip => attackClip;

    public string DisplayName => classData.name;
    public string Description => classData.Description;
    public string Tip => classData.Tip;
    public BaseStatsSO Stats => classData.Stats;
    public IReadOnlyList<AbilityBinding> Abilities => classData.AbilityBindings;

    /// <summary>Preview clip of an ability; null when none is authored yet.</summary>
    public AnimationClip GetAbilityClip(AbilityDefinition ability)
    {
        foreach (AbilityClip entry in abilityClips)
        {
            if (entry.Ability == ability) return entry.Clip;
        }
        return null;
    }
}

[System.Serializable]
public class AbilityClip
{
    public AbilityDefinition Ability;
    public AnimationClip Clip;
}
