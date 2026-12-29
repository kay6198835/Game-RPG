using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace UIFlow
{
    /// <summary>
    /// Bộ điều khiển của scene GameplayUI (được load Additive chồng lên scene gameplay).
    /// - Phím tắt: I = Túi đồ, C = Bảng chỉ số (StatsPanel), K = Kỹ năng, J = Nhiệm vụ (đổi được trong Cài đặt). Esc do UIManager lo.
    /// - Nghe UIEvents (hộp thoại, cửa hàng, thông báo, cooldown) và sự kiện chết của người chơi.
    /// </summary>
    public class GameplayUIController : MonoBehaviour
    {
        // Thứ tự trang trong TabWindow — phải khớp với mảng pages trong Inspector.
        private const int CharacterTab = 1;

        [SerializeField] private UIManager uiManager;
        [SerializeField] private HUDPanel hud;
        [SerializeField] private TabWindow tabWindow;
        [SerializeField] private DialoguePanel dialoguePanel;
        [SerializeField] private ShopPanel shopPanel;
        [SerializeField] private GameOverPanel gameOverPanel;
        [SerializeField] private ConfirnPanel confirnPanel;
        [SerializeField] private StatsPanel statsPanel;
        [SerializeField] private ClassPreviewPanel classPreviewPanel;
        [SerializeField] private Button openStatsButton;

        private void OnEnable()
        {
            UIEvents.DialogueRequested += OnDialogueRequested;
            UIEvents.ShopRequested += OnShopRequested;
            UIEvents.StatRequested += OnStatsRequested;
            // Chưa có panel trong scene thì không nghe, để bệ Champion áp class ngay thay vì bấm mà không có gì.
            if (classPreviewPanel != null) UIEvents.ClassPreviewRequested += OnClassPreviewRequested;
            UIEvents.NotificationRequested += OnNotification;
            UIEvents.InteractiveNotificationRequested += OnInteractiveNotification;
            UIEvents.SkillUsed += OnSkillUsed;
            UIServices.Player.PlayerDied += OnPlayerDied;
            UIEvents.OpenConfirnPanel += OnConfirnPanel;
            UIEvents.ReturnToMainMenuRequested += OnReturnToMainMenu;
        }

        private void OnDisable()
        {
            UIEvents.DialogueRequested -= OnDialogueRequested;
            UIEvents.ShopRequested -= OnShopRequested;
            UIEvents.StatRequested -= OnStatsRequested;
            UIEvents.ClassPreviewRequested -= OnClassPreviewRequested;
            UIEvents.NotificationRequested -= OnNotification;
            UIEvents.InteractiveNotificationRequested -= OnInteractiveNotification;
            UIEvents.SkillUsed -= OnSkillUsed;
            UIServices.Player.PlayerDied -= OnPlayerDied;
            UIEvents.OpenConfirnPanel -= OnConfirnPanel;
            UIEvents.ReturnToMainMenuRequested -= OnReturnToMainMenu;
        }

        private void Start()
        {
            if (openStatsButton != null) openStatsButton.onClick.AddListener(ToggleStats);

            // Scene gameplay nào cũng nên có EventSystem riêng. Nếu thiếu (ví dụ mở thẳng scene GameplayUI),
            // tạo một cái để nút bấm vẫn hoạt động. Không tạo khi đã có → tránh cảnh báo "2 EventSystem".
            if (EventSystem.current == null)
            {
                GameObject eventSystem = new("EventSystem (GameplayUI)", typeof(EventSystem), typeof(InputSystemUIInputModule));
                eventSystem.transform.SetParent(transform, false);
            }
        }

        private void Update()
        {
            // Không mở cửa sổ đè lên hộp thoại / Game Over / menu tạm dừng.
            bool free = uiManager.IsAtRoot || uiManager.Top == tabWindow || uiManager.Top == statsPanel;
            if (!free) return;

            // Inventory and Quest tabs are hidden from the demo, so I opens the Character tab.
            if (UIInput.WasPressed(KeyBindings.Inventory)) ToggleTab(CharacterTab);
        }

        /// <summary>Mở cửa sổ ở tab chỉ định; bấm lại đúng phím của tab đang mở thì đóng.</summary>
        public void ToggleTab(int tab)
        {
            if (uiManager.IsOpen(tabWindow) && tabWindow.CurrentTab == tab)
            {
                uiManager.Close(tabWindow);
                return;
            }
            if (statsPanel != null && uiManager.IsOpen(statsPanel)) uiManager.Close(statsPanel);
            uiManager.Open(tabWindow);
            tabWindow.SelectTab(tab);
        }

        public void OpenCharacter() => ToggleTab(CharacterTab);

        /// <summary>Mở / đóng bảng chỉ số. Đang mở cửa sổ tab thì đóng nó trước, tránh hai cửa sổ dừng game chồng nhau.</summary>
        public void ToggleStats()
        {
            if (statsPanel == null) return;
            if (uiManager.IsOpen(statsPanel))
            {
                uiManager.Close(statsPanel);
                return;
            }
            if (uiManager.IsOpen(tabWindow)) uiManager.Close(tabWindow);
            uiManager.Open(statsPanel);
        }

        // Dialogue is hidden from the demo: finish at once so callers waiting on onFinished still continue.
        private void OnDialogueRequested(IReadOnlyList<DialogueLine> lines, Action onFinished) => onFinished?.Invoke();

        private void OnShopRequested(IShopSource shop)
        {
            shopPanel.SetShop(shop);
            uiManager.Open(shopPanel);
        }
        private void OnStatsRequested() => uiManager.Open(statsPanel);

        private void OnClassPreviewRequested(ClassPreviewData preview, Action onChosen)
        {
            classPreviewPanel.SetPreview(preview, onChosen);
            uiManager.Open(classPreviewPanel);
        }

        private void OnInteractiveNotification(InteractData data) => hud.InteractiveNotifications.Switch(data);
        private void OnNotification(string message) => hud.Notifications.Show(message);

        private void OnSkillUsed(int index) => hud.Hotbar.TriggerCooldown(index);

        private void OnPlayerDied()
        {
            uiManager.CloseAll();
            uiManager.Open(gameOverPanel);
        }

        // Boss chết → player tương tác → gameplay gọi UIEvents.RequestReturnToMainMenu().
        private void OnReturnToMainMenu()
        {
            uiManager.CloseAll();
            SceneFlow.ReturnToMainMenu();
        }

        private void OnConfirnPanel(ConfirnData data)
        {
            confirnPanel.SetConfirm(data);
            uiManager.Open(confirnPanel);
        }
    }
}
