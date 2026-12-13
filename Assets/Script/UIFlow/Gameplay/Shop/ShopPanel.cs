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
                    rarity = shopController.ItemShopList[index].Rarity,
                    buyPrice = shopController.ItemShopList[index].Value,
                };
                _rows[index].Bind(itemData
                       , hovered => viewDetail.Show(itemData)
                       , () => OnBuyItem(index)
                    );
            }
        }

        public void OnRefresh()
        {
            shopController.Reroll();
            Rebuild();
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
            goldText.text = shopController.CoinCurrent.ToString();
            rerollCostText.text = shopController.RerollCost.ToString();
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
