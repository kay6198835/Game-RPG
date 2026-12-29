using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIFlow
{
    /// <summary>Một dòng trong cửa hàng (mua hoặc bán). Rê chuột để xem tooltip so sánh.</summary>
    public class ShopItemRow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text priceText;
        [SerializeField] private TMP_Text rarityText;
        [SerializeField] private Button actionButton;

        private Action<ItemData> _onHover;
        private ItemData _item;
        private Action _onExit;

        public void Bind(ItemData item, Action<ItemData> onHover,
         Action onBuy)
        {
            _item = item;
            _onHover = onHover;
            // _onExit = onExit;
            UIClipPlayer.For(icon).Play(item.iconClip, item.icon);
            icon.color = item.icon != null ? Color.white : item.iconColor;
            nameText.text = item.displayName;
            rarityText.text = $"<color=#{ColorUtility.ToHtmlStringRGB(ItemTooltip.RarityColor(item.rarity))}>{item.rarity}</color>";
            priceText.text = $"<color=#FFD54A>{item.buyPrice}</color>";
            // actionButton.GetComponentInChildren<TMP_Text>().text = actionLabel;
            actionButton.onClick.RemoveAllListeners();
            actionButton.onClick.AddListener(() => onBuy());
        }

        public void ClearData()
        {
            _onHover = null;
            _onExit = null;
            UIClipPlayer.For(icon).Stop();
            icon.sprite = null;
            icon.color = Color.white;
            nameText.text = "";
            priceText.text = "";
            actionButton.onClick.RemoveAllListeners();
        }

        public void OnPointerEnter(PointerEventData eventData) => _onHover?.Invoke(_item);

        public void OnPointerExit(PointerEventData eventData) => _onExit?.Invoke();
    }
}
