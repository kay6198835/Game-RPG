using TMPro;
using UnityEngine;

namespace UIFlow
{
    /// <summary>
    /// HUD = panel gốc của scene GameplayUI. Neo (anchor) theo góc để không vỡ ở mọi độ phân giải:
    /// máu/mana góc trên-trái, minimap trên-phải, hotbar dưới-giữa, nhiệm vụ bên phải, thông báo trái-giữa.
    /// Cập nhật theo sự kiện StatsChanged, không đọc dữ liệu mỗi frame.
    /// </summary>
    public class HUDPanel : UIPanel
    {
        [SerializeField] private StatBar hpBar;
        [SerializeField] private StatBar manaBar;
        [SerializeField] private StatBar expBar;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private SkillHotbar hotbar;
        [SerializeField] private NotificationFeed notifications;
        [SerializeField] private InteractiveNotifi interactiveNotifi;

        public SkillHotbar Hotbar => hotbar;
        public NotificationFeed Notifications => notifications;
        public InteractiveNotifi InteractiveNotifications => interactiveNotifi;

        private void OnEnable()
        {
            UIServices.Player.StatsChanged += Refresh;
            UIServices.Player.HotbarChanged += RebuildHotbar;
        }

        private void OnDisable()
        {
            UIServices.Player.StatsChanged -= Refresh;
            UIServices.Player.HotbarChanged -= RebuildHotbar;
        }

        private void Start()
        {
            RebuildHotbar();
            Refresh(UIServices.Player.GetStats());
        }

        private void RebuildHotbar() => hotbar.Build(UIServices.Player.GetHotbar());

        private void Refresh(PlayerStatsData stats)
        {
            hpBar.SetValue(stats.currentHP, stats.maxHP);
            manaBar.SetValue(stats.currentMana, stats.maxMana);
            // DEC-010 C10: EXP removed from the demo.
            expBar.gameObject.SetActive(false);
            nameText.text = $"{stats.characterName}  <size=75%><color=#BBB>{stats.className}</color></size>";
            levelText.text = stats.level.ToString();
        }
    }
}
