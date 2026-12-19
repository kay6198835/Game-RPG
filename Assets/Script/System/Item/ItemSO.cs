using System.Collections.Generic;
using UIFlow;
using UnityEngine;

[CreateAssetMenu(menuName = "Item SO/Item")]
public class ItemSO : ScriptableObject
{
    [field: SerializeField] public Sprite ItemSprite { get; private set; }
    [field: SerializeField] public ItemRarity Rarity { get; private set; }
    [field: SerializeField] public string ItemName { get; private set; }
    [field: SerializeField] public List<ItemEffectDefinitionSO> effects { get; private set; } = new List<ItemEffectDefinitionSO>();
    [field: SerializeField] public AnimationClip  AnimationClip { get; private set; }
    [field: SerializeField, TextArea(2, 5)] public string Description;
    [Tooltip("Icon các class dùng được món này. Khung chi tiết trong Shop hiện tối đa 3.")]
    [SerializeField] private List<Sprite> classIcons = new List<Sprite>();
    public IReadOnlyList<Sprite> ClassIcons => classIcons;
    public IReadOnlyList<ItemEffectDefinitionSO> Effects => effects;
    [SerializeField] protected string id;
    public string Id => id;

#if UNITY_EDITOR
    protected void OnValidate()
    {
        // Chỉ gán 1 lần, không ghi đè nếu đã có
        if (string.IsNullOrEmpty(id))
        {
            id = System.Guid.NewGuid().ToString();
            UnityEditor.EditorUtility.SetDirty(this);
        }
    }
#endif
}
