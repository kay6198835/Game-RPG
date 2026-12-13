using System.Collections.Generic;
using TMPro;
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

        protected override void OnShown()
        {

            //UIServices.Inventory.Changed += Rebuild;
        }

        protected override void OnHidden()
        {
            CloseSelf();
            //UIServices.Inventory.Changed -= Rebuild;
            //viewDetail.Hide();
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
                       // , label, onAction,
                       , hovered => viewDetail.Show(itemData)
                       , () => OnBuyItem(index)
                    //      showSellPrice: container == sellContainer),
                    //     tooltip.Hide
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
            if (shopController.ItemShopList.Count == 0)
            {
                this.shopController.SetShop();
                for (int i = 0; i < shopController.ItemShopList.Count; i++)
                {
                    ShopItemRow row = Instantiate(itemShopPrefab.gameObject, Vector3.zero, Quaternion.identity, buyContainer).GetComponent<ShopItemRow>();
                    _rows.Add(row);
                }
                Rebuild();
            }
            goldText.text = shopController.CoinCurrent.ToString();
            rerollCostText.text = shopController.RerollCost.ToString();
        }

        public void OnRollIteom()
        {

        }
    }
}
