using System.Collections.Generic;
using UIFlow;
using UnityEngine;
[CreateAssetMenu(menuName = "Item SO/Item Depot")]
public class DepotItem : ScriptableObject
{
    [Header("Item theo tier")]
    [SerializeField] private List<ItemSO> commonItems = new List<ItemSO>();
    [SerializeField] private List<ItemSO> rareItems = new List<ItemSO>();
    [SerializeField] private List<ItemSO> epicItems = new List<ItemSO>();
    [SerializeField] private List<ItemSO> legendaryItems = new List<ItemSO>();

    [Header("Tỷ lệ rơi")]
    [Tooltip("Mỗi TierRate là % tuyệt đối cho một lần roll. Tổng các dòng = tỷ lệ rơi đồ của kho này. " +
             "VD Common 50 + Epic 10 + Rare 5 → 65% rơi đồ, 35% không rơi gì.")]
    [SerializeField] private List<DropRateItemSlot> listTierValidItems = new List<DropRateItemSlot>();

    [Tooltip("Chỉ đọc. Tổng TierRate SAU KHI đã loại các tier có list item trống.")]
    [SerializeField] private float rateDepotDropItem;

    private static readonly List<ItemSO> EmptyList = new List<ItemSO>();

    /// <summary>4 tier của kho, theo thứ tự list. Mảng tĩnh để duyệt tier không cấp phát.</summary>
    public static readonly ItemRarity[] SupportedTiers =
        { ItemRarity.Common, ItemRarity.Rare, ItemRarity.Epic, ItemRarity.Legendary };

    private readonly List<DropRateItemSlot> _rollableTiers = new List<DropRateItemSlot>();
    private readonly List<DepotItemSlot> _allSlots = new List<DepotItemSlot>();
    private float _totalDropRate;
    private bool _cacheBuilt;

    private void OnEnable() => _cacheBuilt = false;

    private void OnValidate()
    {
        _cacheBuilt = false;
        FitRates();
    }

    /// <summary>Buộc dựng lại cache tier ở lần roll kế tiếp. Gọi sau khi sửa bảng từ code hoặc editor tool.</summary>
    public void InvalidateCache() => _cacheBuilt = false;

    /// <summary>Tỷ lệ rơi đồ thực tế (%), đã loại tier rate 0 và tier không có item.</summary>
    public float TotalDropRate
    {
        get
        {
            if (!_cacheBuilt) BuildCache();
            return _totalDropRate;
        }
    }

    /// <summary>Các tier thực sự tham gia roll. Dùng cho editor tool và chẩn đoán.</summary>
    public IReadOnlyList<DropRateItemSlot> RollableTiers
    {
        get
        {
            if (!_cacheBuilt) BuildCache();
            return _rollableTiers;
        }
    }

    /// <summary>Bảng tier designer khai, chưa lọc. Dùng cho editor tool để so với RollableTiers.</summary>
    public IReadOnlyList<DropRateItemSlot> DeclaredTiers => listTierValidItems;

    /// <summary>Toàn bộ item của 4 tier dạng (item, tier), gồm cả ô trống. Chỉ cho editor tool / QA / test.</summary>
    public IReadOnlyList<DepotItemSlot> listItems
    {
        get
        {
            if (!_cacheBuilt) BuildCache();
            return _allSlots;
        }
    }

    public IReadOnlyList<ItemSO> GetItemsOfTier(ItemRarity rarityTier)
    {
        switch (rarityTier)
        {
            case ItemRarity.Common: return commonItems ?? EmptyList;
            case ItemRarity.Rare: return rareItems ?? EmptyList;
            case ItemRarity.Epic: return epicItems ?? EmptyList;
            case ItemRarity.Legendary: return legendaryItems ?? EmptyList;
            default: return EmptyList;
        }
    }

    private void BuildCache()
    {
        _rollableTiers.Clear();
        _totalDropRate = 0f;

        foreach (var tier in listTierValidItems)
        {
            if (tier == null || tier.TierRate <= 0f) continue;
            if (!HasItemOfTier(tier.RarityTier)) continue;

            _rollableTiers.Add(tier);
            _totalDropRate += tier.TierRate;
        }

        _allSlots.Clear();
        foreach (ItemRarity tier in SupportedTiers)
        {
            foreach (var item in GetItemsOfTier(tier))
                _allSlots.Add(new DepotItemSlot(item, tier));
        }

        _cacheBuilt = true;
    }

    public bool HasItemOfTier(ItemRarity rarityTier) => CountItemsOfTier(rarityTier) > 0;

    public int CountItemsOfTier(ItemRarity rarityTier)
    {
        int count = 0;
        var items = GetItemsOfTier(rarityTier);
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] != null) count++;
        }
        return count;
    }

    /// <summary>
    /// Một lần roll cộng dồn quyết định cả "có rơi không" lẫn "rơi tier nào".
    /// Dải [0, TotalDropRate) chia cho các tier theo đúng TierRate; dải [TotalDropRate, 100) là không rơi.
    /// </summary>
    public bool TryRollItem(out ItemSO item, out ItemRarity tier)
    {
        item = null;
        tier = ItemRarity.Common;

        if (!_cacheBuilt) BuildCache();
        if (_rollableTiers.Count == 0) return false;

        float roll = Random.Range(0f, GameConstants.Formula.PERCENT);
        float acc = 0f;

        for (int i = 0; i < _rollableTiers.Count; i++)
        {
            acc += _rollableTiers[i].TierRate;
            if (roll >= acc) continue;

            tier = _rollableTiers[i].RarityTier;
            item = GetRandomItemByRarity(tier);
            return item != null;
        }

        return false;
    }

    public bool TryRollItem(out ItemSO item) => TryRollItem(out item, out _);

    public ItemSO GetRandomItem() => TryRollItem(out ItemSO item) ? item : null;

    // Reservoir sampling: chọn đều trong tier, bỏ qua ô trống, không cấp phát list tạm.
    // Đường này chạy mỗi lần quái chết nên phải zero-alloc (.claude/rules/gameplay-code.md).
    public ItemSO GetRandomItemByRarity(ItemRarity rarityTier)
    {
        ItemSO chosen = null;
        int seen = 0;
        var items = GetItemsOfTier(rarityTier);

        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] == null) continue;

            seen++;
            if (Random.Range(0, seen) == 0) chosen = items[i];
        }

        return chosen;
    }

    public ItemSO GetItemByRarity(ItemRarity rarityTier)
    {
        var items = GetItemsOfTier(rarityTier);
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] != null) return items[i];
        }
        return null;
    }

    private void FitRates()
    {
        BuildCache();
        rateDepotDropItem = _totalDropRate;

#if UNITY_EDITOR
        float declared = 0f;
        foreach (var tier in listTierValidItems)
        {
            if (tier == null) continue;
            declared += tier.TierRate;

            if (tier.TierRate > 0f && !HasItemOfTier(tier.RarityTier))
            {
                Debug.LogWarning(
                    $"[{nameof(DepotItem)}] {name}: tier {tier.RarityTier} khai TierRate {tier.TierRate} " +
                    $"nhưng list {tier.RarityTier} không có item nào — tier bị loại khỏi tổng và khỏi vòng roll.",
                    this);
            }
        }

        if (declared > GameConstants.Formula.PERCENT)
        {
            Debug.LogWarning(
                $"[{nameof(DepotItem)}] {name}: tổng TierRate khai là {declared} > 100. " +
                $"Phần vượt quá 100 không bao giờ trúng — các tier ở cuối danh sách sẽ bị cắt cụt.",
                this);
        }
#endif
    }
}

/// <summary>Cặp (item, tier) chỉ để đọc — dựng từ 4 list tier của DepotItem, không serialize.</summary>
public class DepotItemSlot
{
    public ItemSO DepotItem { get; private set; }
    public ItemRarity RarityTier { get; private set; }

    public DepotItemSlot() { }

    public DepotItemSlot(ItemSO item, ItemRarity rarityTier)
    {
        DepotItem = item;
        RarityTier = rarityTier;
    }
}

[System.Serializable]
public class DropRateItemSlot
{
    [field: SerializeField, Range(0f, 100f)] public float TierRate { get; private set; }
    [field: SerializeField] public ItemRarity RarityTier { get; private set; }

    // Unity Inspector cần constructor không tham số để bấm "+" thêm dòng vào list.
    public DropRateItemSlot() { }

    public DropRateItemSlot(ItemRarity rarityTier)
    {
        RarityTier = rarityTier;
    }
}

