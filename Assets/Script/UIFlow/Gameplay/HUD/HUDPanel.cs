using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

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
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private SkillHotbar hotbar;
        [SerializeField] private NotificationFeed notifications;
        [SerializeField] private InteractiveNotifi interactiveNotifi;
        [SerializeField] private TMP_Text hintsText;

        public SkillHotbar Hotbar => hotbar;
        public NotificationFeed Notifications => notifications;
        public InteractiveNotifi InteractiveNotifications => interactiveNotifi;

        private void OnEnable()
        {
            UIServices.Player.StatsChanged += Refresh;
            UIServices.Player.HotbarChanged += RebuildHotbar;
            UIServices.Player.HotbarCostsChanged += hotbar.RefreshCosts;
        }

        private void OnDisable()
        {
            UIServices.Player.StatsChanged -= Refresh;
            UIServices.Player.HotbarChanged -= RebuildHotbar;
            UIServices.Player.HotbarCostsChanged -= hotbar.RefreshCosts;
        }

        private void Start()
        {
            RebuildHotbar();
            Refresh(UIServices.Player.GetStats());
            RefreshHints();
        }

        // Đọc phím thật thay vì ghi cứng: phím mở bảng nhân vật đổi được trong Cài đặt, phím nhặt và lướt nằm ở PlayerInput.
        private void RefreshHints()
        {
            if (hintsText == null) return;
            using var input = new global::PlayerInput();
            string character = KeyBindings.DisplayName(KeyBindings.Get(KeyBindings.Inventory));
            string pickUp = input.Control.ResourceReceiver.GetBindingDisplayString();
            string dash = input.Control.Dash.GetBindingDisplayString();
            hintsText.text = $"[{character}] Thông tin nhân vật [{pickUp}] Nhặt vật phẩm [{dash}] Lướt";
        }

        private void RebuildHotbar() => hotbar.Build(UIServices.Player.GetHotbar());

        private void Refresh(PlayerStatsData stats)
        {
            hpBar.SetValue(stats.currentHP, stats.maxHP);
            manaBar.SetValue(stats.currentMana, stats.maxMana);
            nameText.text = stats.className;
            levelText.text = stats.level.ToString();
        }
    }
}
