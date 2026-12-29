using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace UIFlow
{
    /// <summary>
    /// Trang Nhân vật (chỉ xem): dải trên cùng tên class + cấp (trái) và HP / Mana (phải), cột trái chỉ số chính, cột phải chỉ số phụ.
    /// Bố cục và dòng chỉ số dùng lại của StatsPanel (StatRowView), nhưng không có nút −/+ — cộng điểm ở bonfire.
    /// </summary>
    public class CharacterPanel : TabPage
    {
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private TMP_Text expText;
        [SerializeField] private TMP_Text headerText;
        [SerializeField] private Transform primaryContainer;
        [SerializeField] private Transform derivedContainer;
        [SerializeField] private StatRowView primaryRowTemplate;
        [SerializeField] private StatRowView derivedRowTemplate;

        private readonly Dictionary<StatType, StatRowView> _rows = new();

        public override string Title => "Nhân vật";

        private void Awake()
        {
            primaryRowTemplate.gameObject.SetActive(false);
            derivedRowTemplate.gameObject.SetActive(false);
        }

        private void OnEnable() => UIServices.Player.StatsChanged += Refresh;

        private void OnDisable() => UIServices.Player.StatsChanged -= Refresh;

        public override void OnTabShown() => Refresh(UIServices.Player.GetStats());

        private void Refresh(PlayerStatsData stats)
        {
            nameText.text = stats.className;
            levelText.text = $"Cấp {stats.level}";
            levelText.text = $"Cấp {stats.level}";
            expText.text = $"{stats.exp}/{stats.expToNextLevel}";
            headerText.text = $"HP {Mathf.CeilToInt(stats.currentHP)} / {Mathf.CeilToInt(stats.maxHP)}" +
                              $"    Mana {Mathf.CeilToInt(stats.currentMana)} / {Mathf.CeilToInt(stats.maxMana)}";

            foreach (StatRowData row in UIServices.Player.GetStatRows())
            {
                GetOrCreateRow(row).Bind(row, false, false);
            }
        }

        private StatRowView GetOrCreateRow(StatRowData row)
        {
            if (_rows.TryGetValue(row.statType, out StatRowView view)) return view;

            StatRowView template = row.isPrimary ? primaryRowTemplate : derivedRowTemplate;
            view = Instantiate(template, row.isPrimary ? primaryContainer : derivedContainer);
            view.gameObject.SetActive(true);
            view.Init(row.statType, null);
            _rows[row.statType] = view;
            return view;
        }
    }
}
