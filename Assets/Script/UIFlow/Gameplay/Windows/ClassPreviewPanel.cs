using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UIFlow
{
    /// <summary>
    /// Xem trước class ở bệ Champion. Tab Tấn công chạy clip tấn công; tab Kỹ năng chạy kỹ năng đang chọn.
    /// Panel không tự đổi class: bấm Chọn chỉ gọi lại callback của bệ, phần áp dữ liệu nằm ở gameplay.
    /// </summary>
    public class ClassPreviewPanel : UIPanel
    {
        private const string NoDescription = "<color=#888>Chưa có mô tả</color>";

private static readonly StatType[] PrimaryStats = GetStats(primary: true);
private static readonly StatType[] DerivedStats = GetStats(primary: false);

private static StatType[] GetStats(bool primary)
{
    List<StatType> result = new();
    foreach (StatType type in (StatType[])Enum.GetValues(typeof(StatType)))
    {
        if (type.IsPrimary() == primary) result.Add(type);
    }
    return result.ToArray();
}

        [Header("Class")]
        [SerializeField] private Image previewImage;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private TMP_Text tipText;

        [Header("Chỉ số (cột tên + cột giá trị)")]
        [SerializeField] private TMP_Text primaryNamesText;
        [SerializeField] private TMP_Text primaryValuesText;
        [SerializeField] private TMP_Text derivedNamesText;
        [SerializeField] private TMP_Text derivedValuesText;

        [Header("Tab")]
        [SerializeField] private Button attackTabButton;
        [SerializeField] private Button abilityTabButton;
        [SerializeField] private GameObject abilityGroup;

        [Header("Kỹ năng (3 mảng cùng thứ tự)")]
        [SerializeField] private Button[] abilityButtons;
        [SerializeField] private Image[] abilityIcons;
        [SerializeField] private TMP_Text[] abilityLabels;
        [SerializeField] private TMP_Text abilityNameText;
        [SerializeField] private TMP_Text abilityDescriptionText;

        [Header("Nút")]
        [SerializeField] private Button chooseButton;
        [SerializeField] private Button backButton;

        [SerializeField] private Color normalColor = new(1f, 1f, 1f, 0.15f);
        [SerializeField] private Color selectedColor = new(0.95f, 0.7f, 0.2f);

        private readonly List<AbilityDefinition> _abilities = new();
        private readonly StringBuilder _names = new();
        private readonly StringBuilder _values = new();
        private ClassPreviewData _preview;
        private Action _onChosen;

        protected override void Awake()
        {
            base.Awake();
            attackTabButton.onClick.AddListener(ShowAttack);
            abilityTabButton.onClick.AddListener(ShowAbilities);
            chooseButton.onClick.AddListener(Choose);
            backButton.onClick.AddListener(CloseSelf);
            for (int i = 0; i < abilityButtons.Length; i++)
            {
                int index = i;
                abilityButtons[i].onClick.AddListener(() => SelectAbility(index));
            }
        }

        /// <summary>Gọi trước khi mở panel. onChosen chỉ chạy khi người chơi bấm Chọn.</summary>
        public void SetPreview(ClassPreviewData preview, Action onChosen)
        {
            _preview = preview;
            _onChosen = onChosen;

            nameText.text = preview.DisplayName;
            descriptionText.text = OrPlaceholder(preview.Description);
            tipText.text = preview.Tip;
            tipText.enabled = !string.IsNullOrEmpty(preview.Tip);
            FillStats(preview.Stats);
            FillAbilities(preview.Abilities);
            ShowAttack();
        }

        protected override void OnHidden()
        {
            UIClipPlayer.For(previewImage).Stop();
            _preview = null;
            _onChosen = null;
        }

        private void Choose()
        {
            // Đóng trước (hết pause) rồi mới áp class. OnHidden xóa _onChosen nên phải giữ lại.
            Action onChosen = _onChosen;
            CloseSelf();
            onChosen?.Invoke();
        }

        private void ShowAttack()
        {
            if (_preview == null) return;
            SetTab(ability: false);
            PlayClip(_preview.AttackClip);
        }

        private void ShowAbilities()
        {
            if (_preview == null) return;
            SetTab(ability: true);
            SelectAbility(0);
        }

        private void SelectAbility(int index)
        {
            if (_preview == null || index >= _abilities.Count) return;
            AbilityDefinition ability = _abilities[index];
            for (int i = 0; i < abilityButtons.Length; i++) SetSelected(abilityButtons[i], i == index);
            abilityNameText.text = ability.DisplayName;
            abilityDescriptionText.text = OrPlaceholder(ability.Description);
            PlayClip(_preview.GetAbilityClip(ability));
        }

        private void SetTab(bool ability)
        {
            SetSelected(attackTabButton, !ability);
            SetSelected(abilityTabButton, ability);
            abilityGroup.SetActive(ability);
        }

        private void SetSelected(Button button, bool selected) =>
            button.targetGraphic.color = selected ? selectedColor : normalColor;

        private void PlayClip(AnimationClip clip)
        {
            UIClipPlayer.For(previewImage).Play(clip, _preview.PreviewSprite);
            previewImage.enabled = clip != null || _preview.PreviewSprite != null;   // Image không sprite vẽ ra ô trắng
        }

        private void FillAbilities(IReadOnlyList<AbilityBinding> bindings)
        {
            _abilities.Clear();
            foreach (AbilityBinding binding in bindings)
            {
                if (binding?.Ability != null) _abilities.Add(binding.Ability);
            }

            for (int i = 0; i < abilityButtons.Length; i++)
            {
                bool used = i < _abilities.Count;
                abilityButtons[i].gameObject.SetActive(used);
                if (!used) continue;
                abilityIcons[i].sprite = _abilities[i].Icon;
                abilityIcons[i].enabled = _abilities[i].Icon != null;
                abilityLabels[i].text = _abilities[i].DisplayName;
            }
            abilityTabButton.interactable = _abilities.Count > 0;
        }

        // StatSheet riêng cho panel: cùng công thức với nhân vật thật, không đụng tới chỉ số của player đang chơi.
        private void FillStats(BaseStatsSO profile)
        {
            StatSheet sheet = new(profile);
            FillColumn(sheet, PrimaryStats, primaryNamesText, primaryValuesText);
            FillColumn(sheet, DerivedStats, derivedNamesText, derivedValuesText);
        }

        private void FillColumn(StatSheet sheet, StatType[] types, TMP_Text names, TMP_Text values)
        {
            _names.Clear();
            _values.Clear();
            foreach (StatType type in types)
            {
                _names.AppendLine(GameConstants.StatTypeName[type]);
                _values.Append(sheet.GetStatValue(type).ToString("0.##"));
                _values.AppendLine(type == StatType.CritChance ? "%" : "");
            }
            names.text = _names.ToString();
            values.text = _values.ToString();
        }

        private static string OrPlaceholder(string text) => string.IsNullOrEmpty(text) ? NoDescription : text;
    }
}
