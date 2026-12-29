using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UIFlow
{
    /// <summary>
    /// Khung chi tiết món đồ trong Shop, bố cục:
    ///   [icon class ×3] [icon món đồ lớn] [Tên / Bậc / Giá]
    ///   [khung buff — hiệu ứng có lợi]
    ///   [khung debuff — hiệu ứng bất lợi]
    /// Layout nằm trong scene GameplayUI (Shop → DetailContent), vị trí tuyệt đối trong vùng ~682x602.
    /// </summary>
    public class ItemViewDetail : MonoBehaviour
    {
        [SerializeField] private GameObject content;
        [SerializeField] private Image[] classIconSlots;
        [SerializeField] private Image imageItem;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text rarityText;
        [SerializeField] private TMP_Text priceText;
        [SerializeField] private TMP_Text buffText;
        [SerializeField] private TMP_Text debuffText;

        private const string NoneText = "<color=#888>Không có</color>";

        public void Show(ItemData item)
        {
            if (item == null) { ClearData(); return; }
            if (content != null) content.SetActive(true);

            for (int i = 0; i < classIconSlots.Length; i++)
            {
                Sprite classIcon = i < item.classIcons.Count ? item.classIcons[i] : null;
                classIconSlots[i].sprite = classIcon;
                classIconSlots[i].enabled = classIcon != null;
            }

            UIClipPlayer.For(imageItem).Play(item.iconClip, item.icon);
            imageItem.color = item.icon != null ? Color.white : item.iconColor;   // Chưa có sprite → ô màu
            imageItem.enabled = true;

            string rarityHex = ColorUtility.ToHtmlStringRGB(RarityColor(item.rarity));
            nameText.text = $"<color=#{rarityHex}>{item.displayName}</color>";
            rarityText.text = $"<color=#{rarityHex}>{RarityName(item.rarity)}</color>";
            priceText.text = $"Giá: {item.buyPrice} vàng";
            buffText.text = JoinLines(item.buffLines);
            debuffText.text = JoinLines(item.debuffLines);
        }

        public void ClearData()
        {
            // Không có món nào để xem (shop đã bán hết) → ẩn cả khung thay vì để các ô trống.
            if (content != null) content.SetActive(false);
            foreach (Image slot in classIconSlots)
            {
                slot.sprite = null;
                slot.enabled = false;   // Image không có sprite vẽ ra ô trắng → tắt hẳn
            }
            UIClipPlayer.For(imageItem).Stop();
            imageItem.sprite = null;
            imageItem.enabled = false;
            nameText.text = "";
            rarityText.text = "";
            priceText.text = "";
            buffText.text = "";
            debuffText.text = "";
        }

        private static string JoinLines(List<string> lines) => lines.Count > 0 ? string.Join("\n", lines) : NoneText;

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
