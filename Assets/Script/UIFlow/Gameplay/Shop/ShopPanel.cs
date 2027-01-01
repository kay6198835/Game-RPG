using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace UIFlow
{
    /// <summary>
    /// Cửa hàng: cột trái = hàng của NPC (Mua), cột phải = túi đồ người chơi (Bán).
    /// Mọi thay đổi vàng / túi đồ đi qua IInventoryProvider; panel chỉ vẽ lại khi provider báo Changed.
    /// </summary>
    public class ShopPanel : UIPanel
    {
        [SerializeField] private Transform buyContainer;
        [SerializeField] private TMP_Text goldText;
        [SerializeField] private TMP_Text rerollCostText;
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private ItemViewDetail viewDetail;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button rerollButton;
        [SerializeField] private ShopItemRow itemShopPrefab;
        private IShopSource shopController;

        private List<ShopItemRow> _rows = new();

        protected override void Awake()
        {
            base.Awake();
            viewDetail = GetComponentInChildren<ItemViewDetail>();
            closeButton.onClick.AddListener(CloseSelf);
            rerollButton.onClick.AddListener(OnRefresh);
        }

        protected override void OnHidden()
        {
            CloseSelf();
            foreach (var item in _rows)
            {
                item.ClearData();
            }
            viewDetail.ClearData();
        }

        private void Rebuild()
        {
            if (shopController == null) return;
            for (int i = 0; i < shopController.ItemShopList.Count; i++)
            {
                int index = i;
                ItemData itemData = new ItemData
                {
                    displayName = shopController.ItemShopList[index].ItemName,
                    description = shopController.ItemShopList[index].Description,
                    icon = shopController.ItemShopList[index].ItemSprite,
                    iconClip = shopController.ItemShopList[index].AnimationClip,
                    rarity = shopController.ItemShopList[index].Rarity,
                    buyPrice = shopController.ItemShopList[index].Value,
                };
                FillDetail(shopController.ItemShopList[index], itemData);
                _rows[index].gameObject.SetActive(true);   // SetShopSold tắt row; shop sau phải bật lại
                _rows[index].Bind(itemData
                       , hovered => viewDetail.Show(itemData)
                       , () => OnBuyItem(index)
                    );
            }
        }

        /// <summary>
        /// Dịch dữ liệu gameplay của món hàng sang phần UI khung chi tiết cần: icon class và các dòng buff/debuff.
        /// Modifier Recovery = buff, Reduction = debuff.
        /// </summary>
        private static void FillDetail(ItemSO source, ItemData target)
        {
            foreach (Sprite classIcon in source.ClassIcons)
            {
                if (classIcon != null) target.classIcons.Add(classIcon);
            }

            foreach (ItemEffectDefinitionSO effect in source.Effects)
            {
                if (effect is not StatModifierEffect statEffect || statEffect.StatModifierGroup?.GetStatsModifiers == null) continue;
                bool currentOnly = statEffect is ModifierCurrentStatsEffect;   // Hồi/trừ giá trị hiện tại, không đổi chỉ số tối đa
                foreach (StatModifier modifier in statEffect.StatModifierGroup.GetStatsModifiers)
                {
                    if (modifier == null) continue;
                    bool isBuff = modifier.ImpactType == StatImpactType.Recovery;
                    string statName = GameConstants.StatTypeName.TryGetValue(modifier.TargetStatType, out string label)
                        ? label : modifier.TargetStatType.ToString();
                    if (currentOnly) statName += " (hiện tại)";
                    string amount = modifier.Type == ModifierType.Flat
                        ? FormatNumber(modifier.Value)
                        : FormatNumber(modifier.Value * GameConstants.Formula.PERCENT) + "%";
                    (isBuff ? target.buffLines : target.debuffLines).Add($"{statName} {(isBuff ? "+" : "-")}{amount}");
                }
            }
        }

        private static string FormatNumber(float value) =>
            Mathf.Approximately(value, Mathf.Round(value)) ? value.ToString("0") : value.ToString("0.#");

        public void OnRefresh()
        {
            shopController.Reroll();
            Rebuild();
            RefreshCosts();
        }

        private void RefreshCosts()
        {
            goldText.text = shopController.CoinCurrent.ToString();
            rerollCostText.text = shopController.RerollCost.ToString();
            rerollButton.interactable = shopController.CanReroll;
        }

        public void OnBuyItem(int index)
        {
            shopController.BuyItem(index);
            OnHidden();

        }

        public void SetShop(IShopSource shopController)
        {
            this.shopController = shopController;
            this.shopController.SetShop();
            if (_rows == null || _rows.Count == 0)
            {
                for (int i = 0; i < shopController.ItemShopList.Count; i++)
                {
                    ShopItemRow row = Instantiate(itemShopPrefab.gameObject, Vector3.zero, Quaternion.identity, buyContainer).GetComponent<ShopItemRow>();
                    _rows.Add(row);
                }
            }
            if (shopController.ItemShopList.Count > 0)
            {
                Rebuild();
            }
            else
            {
                SetShopSold();
            }
            RefreshCosts();
        }

        public void SetShopSold()
        {
            foreach (var item in _rows)
            {
                item.gameObject.SetActive(false);
            }
            viewDetail.ClearData();
        }
    }
}
