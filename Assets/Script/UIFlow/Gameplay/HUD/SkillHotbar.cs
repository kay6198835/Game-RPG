using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UIFlow
{
    /// <summary>
    /// Hotbar kỹ năng giữa-dưới màn hình. Mỗi ô: màu/biểu tượng, phím, lớp phủ cooldown quay tròn.
    /// Hotbar không đọc input gameplay; ai dùng kỹ năng thì gọi UIEvents.UseSkill(index).
    /// </summary>
    public class SkillHotbar : MonoBehaviour
    {
        [SerializeField] private Transform slotContainer;
        [SerializeField] private GameObject slotTemplate;   // Con: "Icon" (Image), "Cooldown" (Image Filled Radial), "Key" (TMP), "Timer" (TMP), "Cost" (TMP, rich text)

        [Header("Cost")]
        [SerializeField] private List<CostColor> costColors = new()
        {
            new CostColor { type = VitalStatType.Mana, color = new Color(0.55f, 0.8f, 1f) },
            new CostColor { type = VitalStatType.HP, color = new Color(1f, 0.65f, 0.8f) },
            new CostColor { type = VitalStatType.Coin, color = new Color(1f, 0.85f, 0.4f) },
        };
        [SerializeField] private Color unaffordableColor = new(1f, 0.25f, 0.25f);

        [Serializable]
        private struct CostColor
        {
            public VitalStatType type;
            public Color color;
        }

        private class Slot
        {
            public SkillSlotData data;
            public Image cooldownOverlay;
            public TMP_Text timerText;
            public TMP_Text costText;
            public float remaining;
            public float duration;
        }

        private readonly List<Slot> _slots = new();
        private readonly StringBuilder _costBuilder = new();

        private void Awake()
        {
            slotTemplate.SetActive(false);
        }

        public void Build(IReadOnlyList<SkillSlotData> skills)
        {
            foreach (Transform child in slotContainer)
            {
                if (child.gameObject != slotTemplate) Destroy(child.gameObject);
            }
            _slots.Clear();

            foreach (SkillSlotData skill in skills)
            {
                GameObject view = Instantiate(slotTemplate, slotContainer);
                view.SetActive(true);
                Image icon = view.transform.Find("Icon").GetComponent<Image>();
                if (skill.icon != null)
                {
                    icon.sprite = skill.icon;
                    icon.color = Color.white;
                    icon.preserveAspect = true;
                }
                else
                {
                    icon.color = skill.iconColor;
                }
                view.transform.Find("Key").GetComponent<TMP_Text>().text = skill.keyLabel;

                Slot slot = new()
                {
                    data = skill,
                    cooldownOverlay = view.transform.Find("Cooldown").GetComponent<Image>(),
                    timerText = view.transform.Find("Timer").GetComponent<TMP_Text>(),
                    costText = view.transform.Find("Cost").GetComponent<TMP_Text>(),
                    duration = skill.cooldownSeconds,
                };
                slot.cooldownOverlay.fillAmount = 0f;
                slot.timerText.text = string.Empty;
                slot.costText.text = FormatCosts(skill.costs);
                _slots.Add(slot);
            }
        }

        public void RefreshCosts()
        {
            foreach (Slot slot in _slots) slot.costText.text = FormatCosts(slot.data.costs);
        }

        /// <summary>Every cost in the colour of its type, or in the warning colour when the player cannot pay it.</summary>
        public string FormatCosts(IReadOnlyList<SkillCostData> costs)
        {
            _costBuilder.Clear();
            for (int i = 0; i < costs.Count; i++)
            {
                SkillCostData cost = costs[i];
                Color color = cost.Affordable ? ColorOf(cost.Type) : unaffordableColor;
                if (i > 0) _costBuilder.Append(' ');
                _costBuilder.Append("<color=#").Append(ColorUtility.ToHtmlStringRGB(color)).Append('>')
                            .Append(cost.Amount.ToString("0.#")).Append("</color>");
            }
            return _costBuilder.ToString();
        }

        private Color ColorOf(VitalStatType type)
        {
            foreach (CostColor entry in costColors)
            {
                if (entry.type == type) return entry.color;
            }
            return Color.white;
        }

        public void TriggerCooldown(int index)
        {
            if (index < 0 || index >= _slots.Count) return;
            Slot slot = _slots[index];
            if (slot.remaining > 0f) return;   // Đang hồi chiêu
            slot.duration = slot.data.cooldownSeconds;
            slot.remaining = slot.duration;
        }

        private void Update()
        {
            foreach (Slot slot in _slots)
            {
                if (slot.remaining <= 0f) continue;
                // deltaTime (không phải unscaled): cooldown đứng yên khi game tạm dừng.
                slot.remaining = Mathf.Max(0f, slot.remaining - Time.deltaTime);
                slot.cooldownOverlay.fillAmount = slot.duration > 0f ? slot.remaining / slot.duration : 0f;
                slot.timerText.text = slot.remaining > 0f ? slot.remaining.ToString(slot.remaining < 1f ? "0.0" : "0") : string.Empty;
            }
        }
    }
}
