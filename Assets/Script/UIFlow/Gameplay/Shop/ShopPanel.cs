using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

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
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private ItemTooltip tooltip;
        [SerializeField] private Button closeButton;
        [SerializeField] private ShopItemRow itemShopPrefab;
        [SerializeField] private IShopSource shopController;

        private List<ShopItemRow> _rows = new();

        protected override void Awake()
        {
            base.Awake();
            closeButton.onClick.AddListener(CloseSelf);
        }

        protected override void OnShown()
        {

            //UIServices.Inventory.Changed += Rebuild;
        }

        protected override void OnHidden()
        {
            //UIServices.Inventory.Changed -= Rebuild;
            tooltip.Hide();
        }

        private void Rebuild()
        {
            if (shopController == null) return;
            for (int i = 0; i < shopController.ItemShopList.Count; i++)
            {
                ItemData itemData = new ItemData
                {
                    displayName = shopController.ItemShopList[i].name,
                    description = shopController.ItemShopList[i].Description,
                    icon = shopController.ItemShopList[i].ItemSprite,
                    rarity = shopController.ItemShopList[i].Rarity,
                    buyPrice = shopController.ItemShopList[i].Value,
                };
                _rows[i].Bind(itemData
                    // , label, onAction,
                    //     hovered => tooltip.Show(hovered, UIServices.Inventory.GetEquipped(hovered.slotType),
                    //      showSellPrice: container == sellContainer),
                    //     tooltip.Hide
                    );
            }
        }

        public void SetShop(IShopSource shopController)
        {
            if (shopController.ItemShopList.Count == 0)
            {
                this.shopController = shopController;
                this.shopController.SetupShop();
                for (int i = 0; i < shopController.ItemShopList.Count; i++)
                {
                    ShopItemRow row = Instantiate(itemShopPrefab.gameObject, Vector3.zero, Quaternion.identity, buyContainer).GetComponent<ShopItemRow>();
                    _rows.Add(row);
                }
                Rebuild();
            }

        }
    }
}
