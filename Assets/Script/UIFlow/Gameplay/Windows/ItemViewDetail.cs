using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UIFlow
{
    public class ItemViewDetail : MonoBehaviour
    {
        [SerializeField] private Image imageItem;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text rarityText;
        [SerializeField] private TMP_Text priceText;
        [SerializeField] private TMP_Text descriptionText;

        public void Show(ItemData item)
        {
            imageItem.sprite = item.icon;
            nameText.text = item.displayName;
            rarityText.text = $"<color=#{ColorUtility.ToHtmlStringRGB(RarityColor(item.rarity))}>{item.rarity}</color>";
            priceText.text = item.buyPrice.ToString();
            descriptionText.text = item.description;
        }

        public void ClearData()
        {
            imageItem.sprite = null;
            nameText.text = "";
            rarityText.text = "";
            priceText.text = "";
            descriptionText.text = "";
        }
        public static Color RarityColor(ItemRarity rarity) => rarity switch
        {
            ItemRarity.Rare => new Color(0.35f, 0.6f, 1f),
            ItemRarity.Epic => new Color(0.75f, 0.4f, 1f),
            ItemRarity.Legendary => new Color(1f, 0.6f, 0.15f),
            _ => new Color(0.9f, 0.9f, 0.9f),
        };

        private static string RarityName(ItemRarity rarity) => rarity switch
        {
            ItemRarity.Rare => "Hiếm",
            ItemRarity.Epic => "Sử thi",
            ItemRarity.Legendary => "Huyền thoại",
            _ => "Thường",
        };
    }
}