using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UIFlow.EditorTools.UIKit;

namespace UIFlow.EditorTools
{
    /// <summary>Phần dựng scene GameplayUI (HUD + cửa sổ in-game) và 2 prefab world-space (thanh máu, số damage).</summary>
    public static partial class UIFlowBuilder
    {
        // ═════════════════════════ Prefab world-space ═════════════════════════

        private static DamageNumber BuildDamageNumberPrefab()
        {
            GameObject root = new("DamageNumber");
            TextMeshPro text = root.AddComponent<TextMeshPro>();
            text.font = TMP_Settings.defaultFontAsset;
            text.fontSize = 6;
            text.fontStyle = FontStyles.Bold;
            text.alignment = TextAlignmentOptions.Center;
            text.enableWordWrapping = false;
            text.text = "99";
            text.rectTransform.sizeDelta = new Vector2(3f, 1f);
            text.GetComponent<MeshRenderer>().sortingOrder = 100;   // Trên thanh máu (50) và sprite
            root.AddComponent<DamageNumber>();
            return SavePrefab(root, DamageNumberPrefabPath).GetComponent<DamageNumber>();
        }

        private static GameObject SavePrefab(GameObject root, string path)
        {
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        // ═════════════════════════ GameplayUI ═════════════════════════

        private static void BuildGameplayUI(UIDebugConfig config, DamageNumber damageNumberPrefab)
        {
            // Scene này KHÔNG có Camera/EventSystem: nó được load Additive chồng lên scene gameplay (LoadRandomMap),
            // dùng luôn camera và EventSystem của scene đó.
            Scene scene = NewScene();
            Bootstrap(config, applySavedSettings: false);

            Canvas canvas = ScreenCanvas("GameplayCanvas", 10);   // sortingOrder 10: vẽ trên Canvas cũ của LoadRandomMap
            UIManager manager = canvas.gameObject.AddComponent<UIManager>();
            GameplayUIController controller = canvas.gameObject.AddComponent<GameplayUIController>();

            HUDPanel hud = BuildHud(canvas.transform);
            TabWindow tabWindow = BuildTabWindow(canvas.transform);
            DialoguePanel dialogue = BuildDialogue(canvas.transform);
            ShopPanel shop = BuildShop(canvas.transform);
            SettingsPanel settings = BuildSettings(canvas.transform);
            PausePanel pause = BuildPause(canvas.transform, settings);
            GameOverPanel gameOver = BuildGameOver(canvas.transform);
            ConfirnPanel confirn = BuildConfirn(canvas.transform);
            StatsPanel stats = PlaceStatsPanel(canvas.transform);
            ClassPreviewPanel classPreview = PlaceClassPreviewPanel(canvas.transform);

            // Nút mở bảng chỉ số trên HUD — đúng chỗ nút "Open Stats UI" của UI cũ (góc trên-phải; minimap nằm ngay dưới).
            Button statsButton = Btn(hud.transform, "StatsButton", "Chỉ số [C]", 26, AccentColor);
            Place(statsButton.gameObject, TopRight, TopRight, new Vector2(-30, -30), new Vector2(220, 64));
            statsButton.gameObject.SetActive(false);   // Stats open only at a bonfire (DEC-002).
            settings.transform.SetAsLastSibling();

            Wire(manager, ("rootPanel", hud), ("escapeFallbackPanel", pause), ("controlsTimeScale", true));
            Wire(controller, ("uiManager", manager), ("hud", hud), ("tabWindow", tabWindow), ("dialoguePanel", dialogue),
                 ("shopPanel", shop), ("gameOverPanel", gameOver), ("confirnPanel", confirn),
                 ("statsPanel", stats), ("openStatsButton", statsButton), ("classPreviewPanel", classPreview));

            GameObject numbers = new("DamageNumbers");
            numbers.SetActive(false);   // Hidden from the demo (2026-12-21).
            DamageNumberSpawner spawner = numbers.AddComponent<DamageNumberSpawner>();
            Wire(spawner, ("prefab", AssetDatabase.LoadAssetAtPath<DamageNumber>(DamageNumberPrefabPath)));

            Save(scene, GameplayUIPath);
        }

        private static HUDPanel BuildHud(Transform canvas)
        {
            HUDPanel hud = Panel<HUDPanel>(canvas, "HUDPanel", new Color(0, 0, 0, 0), closeOnEscape: false, hidePrevious: false);

            // ── Góc trên-trái: level, tên, máu, mana
            GameObject status = Node("StatusTopLeft", hud.transform);
            Place(status, TopLeft, TopLeft, new Vector2(30, -30), new Vector2(600, 220));
            Image levelBadge = Img(status.transform, "LevelBadge", new Color(0.1f, 0.1f, 0.15f, 0.9f), UIResources.knob);
            Place(levelBadge.gameObject, TopLeft, TopLeft, Vector2.zero, new Vector2(120, 120));
            TextMeshProUGUI level = Txt(levelBadge.transform, "Level", "1", 48, TextAlignmentOptions.Center, AccentColor);
            Stretch(level.gameObject);
            TextMeshProUGUI characterName = Txt(status.transform, "Name", "", 30);
            Place(characterName.gameObject, TopLeft, TopLeft, new Vector2(140, 0), new Vector2(440, 42));
            StatBar hp = Bar(status.transform, "HPBar", new Vector2(140, -48), new Vector2(440, 30), new Color(0.85f, 0.2f, 0.22f), true);
            StatBar mana = Bar(status.transform, "ManaBar", new Vector2(140, -86), new Vector2(440, 22), new Color(0.25f, 0.45f, 0.95f), true);
            // Status icons: 8 px under the mana bar (bottom -108), left-aligned with the bars.
            BuildPlayerStatusStrip(status.transform, new Vector2(140, -116));

            // ── Góc trên-phải, dưới nút Chỉ số: minimap. MinimapCamera (LoadRandomMap) ghi vào MinimapRT, HUD chỉ hiển thị.
            Image minimap = Img(hud.transform, "Minimap", new Color(0f, 0f, 0f, 0.55f), Rounded);
            Place(minimap.gameObject, TopRight, TopRight, new Vector2(-30, -104), new Vector2(220, 220));
            GameObject minimapView = Node("View", minimap.transform);
            Stretch(minimapView, 6, 6, 6, 6);
            RawImage minimapImage = minimapView.AddComponent<RawImage>();
            minimapImage.raycastTarget = false;
            minimapImage.texture = AssetDatabase.LoadAssetAtPath<RenderTexture>(MinimapTexturePath);

            // ── Bên phải: theo dõi nhiệm vụ
            Image questFrame = Img(hud.transform, "QuestTracker", new Color(0f, 0f, 0f, 0.35f), Rounded);
            Place(questFrame.gameObject, TopRight, TopRight, new Vector2(-30, -340), new Vector2(420, 360));
            TextMeshProUGUI questHeader = Txt(questFrame.transform, "Header", "Nhiệm vụ", 28, TextAlignmentOptions.Left, AccentColor);
            Place(questHeader.gameObject, TopLeft, TopLeft, new Vector2(20, -12), new Vector2(380, 40));
            TextMeshProUGUI questBody = Txt(questFrame.transform, "Body", "", 22, TextAlignmentOptions.TopLeft);
            Stretch(questBody.gameObject, 20, 20, 60, 12);
            QuestTracker tracker = questFrame.gameObject.AddComponent<QuestTracker>();
            Wire(tracker, ("bodyText", questBody));
            questFrame.gameObject.SetActive(false);   // No quest data in the demo.

            // ── Dưới-giữa: hotbar kỹ năng
            GameObject hotbarObject = Node("SkillHotbar", hud.transform);
            Place(hotbarObject, BottomCenter, BottomCenter, new Vector2(0, 30), new Vector2(700, 110));
            HLayout(hotbarObject, 12);
            GameObject slot = Node("SlotTemplate", hotbarObject.transform);
            Size(Rect(slot), 100, 100);
            Img(slot.transform, "Frame", new Color(0f, 0f, 0f, 0.6f), Rounded).rectTransform.anchorMin = Vector2.zero;
            Stretch(slot.transform.Find("Frame").gameObject);
            Image icon = Img(slot.transform, "Icon", Color.white, Rounded);
            Stretch(icon.gameObject, 10, 10, 10, 10);
            Image cooldown = Filled(slot.transform, "Cooldown", new Color(0f, 0f, 0f, 0.7f), Image.FillMethod.Radial360);
            Stretch(cooldown.gameObject, 10, 10, 10, 10);
            TextMeshProUGUI key = Txt(slot.transform, "Key", "1", 20, TextAlignmentOptions.BottomLeft);
            Stretch(key.gameObject, 8, 8, 6, 4);
            TextMeshProUGUI timer = Txt(slot.transform, "Timer", "", 34, TextAlignmentOptions.Center);
            Stretch(timer.gameObject);
            TextMeshProUGUI cost = Txt(slot.transform, "Cost", "", 20, TextAlignmentOptions.TopRight);
            cost.enableWordWrapping = false;
            Stretch(cost.gameObject, 8, 8, 6, 4);
            SkillHotbar hotbar = hotbarObject.AddComponent<SkillHotbar>();
            Wire(hotbar, ("slotContainer", hotbarObject.transform), ("slotTemplate", slot));

            // ── Trái-giữa: thông báo tự ẩn
            GameObject feed = Node("Notifications", hud.transform);
            Place(feed, MiddleLeft, MiddleLeft, new Vector2(30, 40), new Vector2(560, 300));
            VLayout(feed, 8, null, TextAnchor.LowerLeft);
            Image entry = Img(feed.transform, "EntryTemplate", new Color(0f, 0f, 0f, 0.6f), Rounded);
            CanvasGroup entryGroup = entry.gameObject.AddComponent<CanvasGroup>();
            entryGroup.blocksRaycasts = false;
            Size(entry, preferredHeight: 50);
            TextMeshProUGUI entryText = Txt(entry.transform, "Text", "", 24, TextAlignmentOptions.MidlineLeft);
            Stretch(entryText.gameObject, 16, 16, 4, 4);
            NotificationFeed notifications = feed.AddComponent<NotificationFeed>();
            Wire(notifications, ("container", feed.transform), ("entryTemplate", entryGroup));

            TextMeshProUGUI hints = Txt(hud.transform, "Hints", "", 20, TextAlignmentOptions.Left, MutedColor);
            Place(hints.gameObject, BottomLeft, BottomLeft, new Vector2(30, 20), new Vector2(500, 84));

            Wire(hud, ("hpBar", hp), ("manaBar", mana), ("nameText", characterName), ("levelText", level),
                 ("hotbar", hotbar), ("notifications", notifications), ("hintsText", hints));
            return hud;
        }

        private static StatBar Bar(Transform parent, string name, Vector2 position, Vector2 size, Color color, bool showText)
        {
            Image background = Img(parent, name, new Color(0f, 0f, 0f, 0.6f), White);
            Place(background.gameObject, TopLeft, TopLeft, position, size);
            Image trail = Filled(background.transform, "Trail", new Color(1f, 0.9f, 0.7f, 0.8f), Image.FillMethod.Horizontal);
            Stretch(trail.gameObject, 2, 2, 2, 2);
            Image fill = Filled(background.transform, "Fill", color, Image.FillMethod.Horizontal);
            Stretch(fill.gameObject, 2, 2, 2, 2);
            TextMeshProUGUI value = null;
            if (showText)
            {
                value = Txt(background.transform, "Value", "", size.y * 0.7f, TextAlignmentOptions.Center);
                Stretch(value.gameObject);
            }
            StatBar bar = background.gameObject.AddComponent<StatBar>();
            Wire(bar, ("fill", fill), ("trail", trail), ("valueText", value));
            return bar;
        }

        private static TabWindow BuildTabWindow(Transform canvas)
        {
            TabWindow panel = Panel<TabWindow>(canvas, "TabWindow", DimColor, pausesGame: true);
            RectTransform window = Window(panel.transform, "Window", new Vector2(1520, 880), null);

            GameObject tabs = Node("Tabs", window);
            Place(tabs, TopLeft, TopLeft, new Vector2(30, -24), new Vector2(1200, 64));
            HLayout(tabs, 12, null, TextAnchor.MiddleLeft);
            string[] titles = { "Túi đồ", "Nhân vật [I]", "Nhiệm vụ" };
            Button[] tabButtons = new Button[titles.Length];
            for (int i = 0; i < titles.Length; i++)
            {
                tabButtons[i] = Btn(tabs.transform, "Tab" + i, titles[i], 26);
                Size(tabButtons[i], 250, 60);
            }
            TextMeshProUGUI tabHint = Txt(window, "TabHint", "Q / E để đổi tab", 20, TextAlignmentOptions.Right, MutedColor);
            Place(tabHint.gameObject, TopRight, TopRight, new Vector2(-110, -40), new Vector2(300, 30));
            Button close = Btn(window, "CloseButton", "X", 30, new Color(0.7f, 0.25f, 0.25f, 0.8f));
            Place(close.gameObject, TopRight, TopRight, new Vector2(-24, -24), new Vector2(64, 60));

            ItemTooltip tooltip = BuildTooltip(panel.transform);
            Image dragIcon = Img(panel.transform, "DragIcon", Color.white, Rounded);
            Place(dragIcon.gameObject, Center, Center, Vector2.zero, new Vector2(90, 90));

            InventoryPanel inventory = BuildInventoryPage(window, tooltip, dragIcon);
            CharacterPanel character = BuildCharacterPage(window);
            QuestPanel quests = BuildQuestPage(window);

            // Tooltip + icon kéo nằm trên cùng để luôn vẽ đè lên các trang.
            dragIcon.transform.SetAsLastSibling();
            tooltip.transform.SetAsLastSibling();

            Wire(panel, ("tabButtons", tabButtons), ("pages", new Object[] { inventory, character, quests }), ("closeButton", close));
            return panel;
        }

        private static GameObject PageRoot(Transform window, string name)
        {
            GameObject page = Node(name, window);
            Stretch(page, 30, 30, 110, 30);
            return page;
        }

        private static ItemTooltip BuildTooltip(Transform parent)
        {
            Image background = Img(parent, "ItemTooltip", new Color(0.05f, 0.05f, 0.08f, 0.97f), Rounded);
            RectTransform rect = Place(background.gameObject, Center, new Vector2(0, 1), Vector2.zero, new Vector2(440, 200));
            VLayout(background.gameObject, 6, new RectOffset(18, 18, 14, 16), TextAnchor.UpperLeft);
            ContentSizeFitter fitter = background.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;   // Cao theo nội dung, rộng cố định 440
            background.gameObject.AddComponent<CanvasGroup>();
            TextMeshProUGUI title = Txt(background.transform, "Title", "", 30);
            TextMeshProUGUI body = Txt(background.transform, "Body", "", 22);
            ItemTooltip tooltip = background.gameObject.AddComponent<ItemTooltip>();
            Wire(tooltip, ("titleText", title), ("bodyText", body));
            rect.SetAsLastSibling();
            return tooltip;
        }

        private static InventoryPanel BuildInventoryPage(Transform window, ItemTooltip tooltip, Image dragIcon)
        {
            GameObject page = PageRoot(window, "InventoryPage");

            GameObject grid = Node("Grid", page.transform);
            Place(grid, TopLeft, TopLeft, Vector2.zero, new Vector2(730, 480));
            GridLayoutGroup layout = grid.AddComponent<GridLayoutGroup>();
            layout.cellSize = new Vector2(110, 110);
            layout.spacing = new Vector2(10, 10);
            layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            layout.constraintCount = 6;   // 24 ô = 6 cột × 4 hàng

            Image frame = Img(grid.transform, "SlotTemplate", new Color(1, 1, 1, 0.1f), Rounded, raycast: true);
            frame.gameObject.AddComponent<CanvasGroup>();
            Image icon = Img(frame.transform, "Icon", Color.white, Rounded);
            Stretch(icon.gameObject, 14, 14, 14, 14);
            TextMeshProUGUI count = Txt(frame.transform, "Count", "", 22, TextAlignmentOptions.BottomRight);
            Stretch(count.gameObject, 6, 10, 6, 6);
            InventorySlot slot = frame.gameObject.AddComponent<InventorySlot>();
            Wire(slot, ("icon", icon), ("rarityFrame", frame), ("countText", count));

            TextMeshProUGUI gold = Txt(page.transform, "Gold", "", 32, TextAlignmentOptions.Left);
            Place(gold.gameObject, TopRight, TopRight, new Vector2(0, 0), new Vector2(600, 50));
            TextMeshProUGUI equipped = Txt(page.transform, "Equipped", "", 26, TextAlignmentOptions.TopLeft);
            Place(equipped.gameObject, TopRight, TopRight, new Vector2(0, -70), new Vector2(600, 260));
            TextMeshProUGUI help = Txt(page.transform, "Help",
                "Kéo thả để sắp xếp.\nChuột phải để mặc.\nRê chuột để xem & so sánh chỉ số.", 22, TextAlignmentOptions.TopLeft, MutedColor);
            Place(help.gameObject, TopRight, TopRight, new Vector2(0, -360), new Vector2(600, 120));

            InventoryPanel inventory = page.AddComponent<InventoryPanel>();
            Wire(inventory, ("gridContainer", grid.transform), ("slotTemplate", slot), ("dragIcon", dragIcon), ("tooltip", tooltip),
                 ("goldText", gold), ("equippedText", equipped));
            return inventory;
        }

        /// <summary>
        /// Tab Nhân vật (chỉ xem): dải thông tin trên cùng, cột trái chỉ số chính (5 dòng cao, giá trị căn phải),
        /// cột phải chỉ số phụ rộng (lưới 2 cột ô 470 đủ chỗ cho tên dài). Dùng chung khung với StatsPanel rồi chỉnh kích thước.
        /// </summary>
        private static CharacterPanel BuildCharacterPage(Transform window)
        {
            GameObject page = PageRoot(window, "CharacterPage");
            Image headerFrame = Img(page.transform, "HeaderFrame", new Color(0f, 0f, 0f, 0.25f), Rounded);
            Place(headerFrame.gameObject, TopLeft, TopLeft, Vector2.zero, new Vector2(1460, 110));
            TextMeshProUGUI header = Txt(headerFrame.transform, "Header", "", 30, TextAlignmentOptions.MidlineRight);
            Stretch(header.gameObject, 24, 24, 10, 10);
            TextMeshProUGUI nameText = Txt(headerFrame.transform, "NameText", "", 42, TextAlignmentOptions.MidlineLeft);
            nameText.fontStyle = FontStyles.Bold;
            Place(nameText.gameObject, MiddleLeft, MiddleLeft, new Vector2(24, 18), new Vector2(700, 52));
            TextMeshProUGUI levelText = Txt(headerFrame.transform, "LevelText", "", 26, TextAlignmentOptions.MidlineLeft, AccentColor);
            Place(levelText.gameObject, MiddleLeft, MiddleLeft, new Vector2(24, -26), new Vector2(700, 36));

            StatRowView primaryView = BuildPrimaryColumn(page.transform, new Vector2(0, -130), out Transform primaryBody);
            ((RectTransform)primaryBody.parent).sizeDelta = new Vector2(440, 610);
            primaryBody.parent.Find("Label").GetComponent<RectTransform>().sizeDelta = new Vector2(400, 44);
            LayoutElement primaryRow = primaryView.GetComponent<LayoutElement>();
            primaryRow.minHeight = primaryRow.preferredHeight = 90;
            Place(primaryView.transform.Find("Value").gameObject, MiddleRight, MiddleRight, new Vector2(-110, 0), new Vector2(120, 70));
            Place(primaryView.transform.Find("Bonus").gameObject, MiddleRight, MiddleRight, new Vector2(-12, 0), new Vector2(96, 70));

            StatRowView derivedView = BuildDerivedColumn(page.transform, new Vector2(0, -130), out Transform derivedBody);
            ((RectTransform)derivedBody.parent).sizeDelta = new Vector2(1000, 610);
            derivedBody.parent.Find("Label").GetComponent<RectTransform>().sizeDelta = new Vector2(940, 44);
            GridLayoutGroup grid = derivedBody.GetComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(470, 60);
            grid.spacing = new Vector2(16, 10);

            CharacterPanel character = page.AddComponent<CharacterPanel>();
            Wire(character, ("nameText", nameText), ("levelText", levelText), ("headerText", header), ("primaryContainer", primaryBody), ("derivedContainer", derivedBody),
                 ("primaryRowTemplate", primaryView), ("derivedRowTemplate", derivedView));
            return character;
        }

        private static QuestPanel BuildQuestPage(Transform window)
        {
            GameObject page = PageRoot(window, "QuestPage");
            Transform list = ScrollList(page.transform, "QuestList");
            Place(list.parent.parent.gameObject, TopLeft, TopLeft, Vector2.zero, new Vector2(520, 720));
            Button template = Btn(list, "QuestButtonTemplate", "Nhiệm vụ", 24);
            template.GetComponentInChildren<TMP_Text>().alignment = TextAlignmentOptions.MidlineLeft;
            Size(template, preferredHeight: 64);

            TextMeshProUGUI detail = Txt(page.transform, "Detail", "", 26, TextAlignmentOptions.TopLeft);
            Place(detail.gameObject, TopRight, TopRight, Vector2.zero, new Vector2(860, 600));
            Toggle track = Tgl(page.transform, "TrackToggle", "Theo dõi trên HUD", 26);
            Place(track.gameObject, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-560, 20), new Vector2(320, 44));

            QuestPanel quests = page.AddComponent<QuestPanel>();
            Wire(quests, ("listContainer", list), ("questButtonTemplate", template), ("detailText", detail), ("trackToggle", track));
            return quests;
        }

        private static DialoguePanel BuildDialogue(Transform canvas)
        {
            // Không có nền phủ màn hình (thấy game phía sau) và không ẩn HUD; vẫn dừng game khi đang nói chuyện.
            DialoguePanel panel = Panel<DialoguePanel>(canvas, "DialoguePanel", new Color(0, 0, 0, 0.001f), hidePrevious: false, pausesGame: true);
            Image box = Img(panel.transform, "Box", new Color(0.05f, 0.05f, 0.09f, 0.95f), Rounded, raycast: true);
            Place(box.gameObject, BottomCenter, BottomCenter, new Vector2(0, 40), new Vector2(1500, 290));
            Button next = box.gameObject.AddComponent<Button>();   // Click bất cứ đâu trên hộp thoại = tiếp / tua nhanh
            next.transition = Selectable.Transition.None;

            TextMeshProUGUI speaker = Txt(box.transform, "Speaker", "", 32, TextAlignmentOptions.Left, AccentColor);
            Place(speaker.gameObject, TopLeft, TopLeft, new Vector2(40, -20), new Vector2(800, 46));
            TextMeshProUGUI body = Txt(box.transform, "Body", "", 30, TextAlignmentOptions.TopLeft);
            Stretch(body.gameObject, 40, 40, 80, 50);
            TextMeshProUGUI hint = Txt(box.transform, "ContinueHint", "Click / Space ›", 22, TextAlignmentOptions.Right, MutedColor);
            Place(hint.gameObject, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-40, 14), new Vector2(400, 36));

            Toggle fastForward = Tgl(box.transform, "FastForwardToggle", "Tua nhanh", 22);
            Place(fastForward.gameObject, TopRight, TopRight, new Vector2(-220, -20), new Vector2(200, 44));
            Button skip = Btn(box.transform, "SkipButton", "Bỏ qua", 24);
            Place(skip.gameObject, TopRight, TopRight, new Vector2(-24, -16), new Vector2(170, 52));

            Wire(panel, ("speakerText", speaker), ("bodyText", body), ("continueHint", hint.gameObject), ("nextButton", next),
                 ("fastForwardToggle", fastForward), ("skipButton", skip));
            return panel;
        }

        private static ShopPanel BuildShop(Transform canvas)
        {
            ShopPanel panel = Panel<ShopPanel>(canvas, "ShopPanel", DimColor, pausesGame: true);
            RectTransform window = Window(panel.transform, "Window", new Vector2(1500, 880), "Cửa hàng — Thợ rèn");
            TextMeshProUGUI gold = Txt(window, "Gold", "", 30, TextAlignmentOptions.Right);
            Place(gold.gameObject, TopRight, TopRight, new Vector2(-120, -30), new Vector2(400, 44));
            Button close = Btn(window, "CloseButton", "X", 30, new Color(0.7f, 0.25f, 0.25f, 0.8f));
            Place(close.gameObject, TopRight, TopRight, new Vector2(-24, -24), new Vector2(64, 60));

            TextMeshProUGUI buyLabel = Txt(window, "BuyLabel", "Mua", 28, TextAlignmentOptions.Left, MutedColor);
            Place(buyLabel.gameObject, TopLeft, TopLeft, new Vector2(40, -100), new Vector2(600, 40));
            Transform buyList = ScrollList(window, "BuyList");
            Place(buyList.parent.parent.gameObject, TopLeft, TopLeft, new Vector2(40, -145), new Vector2(690, 610));
            TextMeshProUGUI sellLabel = Txt(window, "SellLabel", "Bán (túi đồ của bạn)", 28, TextAlignmentOptions.Left, MutedColor);
            Place(sellLabel.gameObject, TopRight, TopRight, new Vector2(-40, -100), new Vector2(690, 40));
            Transform sellList = ScrollList(window, "SellList");
            Place(sellList.parent.parent.gameObject, TopRight, TopRight, new Vector2(-40, -145), new Vector2(690, 610));

            Image row = Img(buyList, "RowTemplate", new Color(1, 1, 1, 0.06f), Rounded, raycast: true);
            Size(row, preferredHeight: 76);
            Image icon = Img(row.transform, "Icon", Color.white, Rounded);
            Place(icon.gameObject, MiddleLeft, MiddleLeft, new Vector2(12, 0), new Vector2(54, 54));
            TextMeshProUGUI itemName = Txt(row.transform, "Name", "", 26, TextAlignmentOptions.MidlineLeft);
            Stretch(itemName.gameObject, 80, 300, 0, 0);
            TextMeshProUGUI price = Txt(row.transform, "Price", "", 26, TextAlignmentOptions.MidlineRight);
            Place(price.gameObject, MiddleRight, MiddleRight, new Vector2(-170, 0), new Vector2(120, 60));
            Button action = Btn(row.transform, "ActionButton", "Mua", 24, AccentColor);
            Place(action.gameObject, MiddleRight, MiddleRight, new Vector2(-12, 0), new Vector2(140, 56));
            ShopItemRow rowView = row.gameObject.AddComponent<ShopItemRow>();
            Wire(rowView, ("icon", icon), ("nameText", itemName), ("priceText", price), ("actionButton", action));

            TextMeshProUGUI message = Txt(window, "Message", "", 24, TextAlignmentOptions.Left, AccentColor);
            Place(message.gameObject, BottomLeft, BottomLeft, new Vector2(40, 40), new Vector2(1200, 50));
            ItemTooltip tooltip = BuildTooltip(panel.transform);

            Wire(panel, ("buyContainer", buyList), ("sellContainer", sellList), ("rowTemplate", rowView), ("goldText", gold),
                 ("messageText", message), ("tooltip", tooltip), ("closeButton", close));
            return panel;
        }

        private static PausePanel BuildPause(Transform canvas, SettingsPanel settings)
        {
            PausePanel panel = Panel<PausePanel>(canvas, "PausePanel", DimColor, hidePrevious: false, pausesGame: true);
            RectTransform window = Window(panel.transform, "Window", new Vector2(560, 620), "Tạm dừng");
            GameObject column = Node("Buttons", window);
            Stretch(column, 50, 50, 110, 40);
            VLayout(column, 18);
            Button resume = Btn(column.transform, "ResumeButton", "Tiếp tục", 30, AccentColor);
            Size(resume, preferredHeight: 80);
            Button save = Btn(column.transform, "SaveButton", "Lưu game", 30);
            Size(save, preferredHeight: 80);
            Button settingsButton = Btn(column.transform, "SettingsButton", "Cài đặt", 30);
            Size(settingsButton, preferredHeight: 80);
            Button menu = Btn(column.transform, "MainMenuButton", "Về menu chính", 30);
            Size(menu, preferredHeight: 80);

            Wire(panel, ("resumeButton", resume), ("saveButton", save), ("settingsButton", settingsButton),
                 ("mainMenuButton", menu), ("settingsPanel", settings));
            return panel;
        }

        // ═════════════════════════ Bảng chỉ số (prefab) ═════════════════════════

        /// <summary>
        /// Đặt StatsPanel.prefab vào canvas, giữ liên kết prefab. Prefab chỉ được tạo khi chưa có file, nên chỉnh tay
        /// trong Prefab Mode không bị ghi đè khi dựng lại scene; muốn dựng lại từ code thì dùng menu Rebuild Stats Panel Prefab.
        /// </summary>
        private static StatsPanel PlaceStatsPanel(Transform canvas)
        {
            StatsPanel prefab = AssetDatabase.LoadAssetAtPath<StatsPanel>(StatsPanelPrefabPath);
            if (prefab == null) prefab = BuildStatsPanelPrefab();
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab.gameObject, canvas);
            Stretch(instance);
            return instance.GetComponent<StatsPanel>();
        }

        /// <summary>Bố cục theo UI stats cũ (Stats_UI_Controller.prefab): Header · 2 cột Primary / Derived · Footer 3 nút.</summary>
        private static StatsPanel BuildStatsPanelPrefab()
        {
            // Dựng dưới một canvas tạm để RectTransform / layout tính đúng kích thước rồi mới lưu prefab.
            Canvas temp = ScreenCanvas("TempCanvas", 0);
            StatsPanel panel = Panel<StatsPanel>(temp.transform, "StatsPanel", DimColor, pausesGame: true);
            RectTransform window = Window(panel.transform, "Window", new Vector2(1400, 940), "Chỉ số nhân vật");
            Button close = Btn(window, "CloseButton", "X", 30, new Color(0.7f, 0.25f, 0.25f, 0.8f));
            Place(close.gameObject, TopRight, TopRight, new Vector2(-24, -24), new Vector2(64, 60));

            StatRowView primaryView = BuildPrimaryColumn(window, new Vector2(40, -100), out Transform primaryBody);
            StatRowView derivedView = BuildDerivedColumn(window, new Vector2(-40, -100), out Transform derivedBody);

            // ── Footer: điểm còn lại + Revert / Restore / Update của UI cũ
            TextMeshProUGUI points = Txt(window, "Points", "", 30, TextAlignmentOptions.MidlineLeft);
            Place(points.gameObject, BottomLeft, BottomLeft, new Vector2(48, 50), new Vector2(520, 70));
            GameObject footer = Node("Footer", window);
            Place(footer, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-40, 46), new Vector2(780, 80));
            HLayout(footer, 20, null, TextAnchor.MiddleRight);
            Button revert = Btn(footer.transform, "RevertButton", "Hoàn tác", 28);
            Size(revert, 240, 76);
            Button respec = Btn(footer.transform, "RespecButton", "Reset điểm", 28, new Color(0.7f, 0.25f, 0.25f, 0.8f));
            Size(respec, 240, 76);
            Button accept = Btn(footer.transform, "AcceptButton", "Xác nhận", 28, AccentColor);
            Size(accept, 240, 76);

            // ── Hàng trên footer: vàng hiện có, giá nâng cấp, nút Nâng cấp
            TextMeshProUGUI gold = Txt(window, "Gold", "Vàng hiện có: <color=#F5B333><b>0</b></color>", 30, TextAlignmentOptions.MidlineLeft);
            Place(gold.gameObject, BottomLeft, BottomLeft, new Vector2(48, 140), new Vector2(520, 76));
            TextMeshProUGUI upgradeCost = Txt(window, "UpgradeCost", "Giá nâng cấp: <color=#F5B333><b>0</b></color>", 30, TextAlignmentOptions.MidlineRight);
            Place(upgradeCost.gameObject, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-300, 140), new Vector2(520, 76));
            Button upgrade = Btn(window, "UpgradeButton", "Nâng cấp", 28, AccentColor);
            Place(upgrade.gameObject, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-40, 140), new Vector2(240, 76));

            Wire(panel, ("pointsText", points), ("primaryContainer", primaryBody), ("derivedContainer", derivedBody),
                 ("primaryRowTemplate", primaryView), ("derivedRowTemplate", derivedView),
                 ("acceptButton", accept), ("revertButton", revert), ("respecButton", respec), ("closeButton", close),
                 ("currentCoin", gold), ("payLevelUp", upgradeCost), ("upgradeButton", upgrade));

            SetLayerRecursive(panel.gameObject);
            panel.transform.SetParent(null, false);
            Object.DestroyImmediate(temp.gameObject);
            return SavePrefab(panel.gameObject, StatsPanelPrefabPath).GetComponent<StatsPanel>();
        }

        /// <summary>Khung "Chỉ số chính" (STR…LUK, dòng có −/+) — dùng chung cho StatsPanel và tab Nhân vật.</summary>
        private static StatRowView BuildPrimaryColumn(Transform parent, Vector2 position, out Transform body)
        {
            Image primaryFrame = Img(parent, "PrimaryStats", new Color(0f, 0f, 0f, 0.25f), Rounded);
            Place(primaryFrame.gameObject, TopLeft, TopLeft, position, new Vector2(560, 600));
            TextMeshProUGUI primaryLabel = Txt(primaryFrame.transform, "Label", "Chỉ số chính", 30, TextAlignmentOptions.Left, MutedColor);
            Place(primaryLabel.gameObject, TopLeft, TopLeft, new Vector2(24, -16), new Vector2(500, 44));
            GameObject primaryBody = Node("Body", primaryFrame.transform);
            Stretch(primaryBody, 20, 20, 76, 20);
            VLayout(primaryBody, 12);

            Image primaryRow = Img(primaryBody.transform, "PrimaryRowTemplate", new Color(1, 1, 1, 0.06f), Rounded);
            Size(primaryRow, preferredHeight: 80);
            TextMeshProUGUI primaryName = Txt(primaryRow.transform, "Name", "STR", 28, TextAlignmentOptions.MidlineLeft);
            Place(primaryName.gameObject, MiddleLeft, MiddleLeft, new Vector2(20, 0), new Vector2(130, 70));
            TextMeshProUGUI primaryValue = Txt(primaryRow.transform, "Value", "0", 30, TextAlignmentOptions.MidlineRight);
            Place(primaryValue.gameObject, MiddleLeft, MiddleLeft, new Vector2(150, 0), new Vector2(100, 70));
            TextMeshProUGUI primaryBonus = Txt(primaryRow.transform, "Bonus", "", 22, TextAlignmentOptions.MidlineLeft, MutedColor);
            Place(primaryBonus.gameObject, MiddleLeft, MiddleLeft, new Vector2(264, 0), new Vector2(100, 70));
            Button decrease = Btn(primaryRow.transform, "DecreaseButton", "-", 34);
            Place(decrease.gameObject, MiddleRight, MiddleRight, new Vector2(-88, 0), new Vector2(64, 60));
            Button increase = Btn(primaryRow.transform, "IncreaseButton", "+", 34, AccentColor);
            Place(increase.gameObject, MiddleRight, MiddleRight, new Vector2(-14, 0), new Vector2(64, 60));
            StatRowView primaryView = primaryRow.gameObject.AddComponent<StatRowView>();
            Wire(primaryView, ("nameText", primaryName), ("valueText", primaryValue), ("bonusText", primaryBonus),
                 ("decreaseButton", decrease), ("increaseButton", increase));
            body = primaryBody.transform;
            return primaryView;
        }

        /// <summary>Khung "Chỉ số phụ" (lưới 2 cột) — dùng chung cho StatsPanel và tab Nhân vật.</summary>
        private static StatRowView BuildDerivedColumn(Transform parent, Vector2 position, out Transform body)
        {
            Image derivedFrame = Img(parent, "DerivedStats", new Color(0f, 0f, 0f, 0.25f), Rounded);
            Place(derivedFrame.gameObject, TopRight, TopRight, position, new Vector2(740, 600));
            TextMeshProUGUI derivedLabel = Txt(derivedFrame.transform, "Label", "Chỉ số phụ", 30, TextAlignmentOptions.Left, MutedColor);
            Place(derivedLabel.gameObject, TopLeft, TopLeft, new Vector2(24, -16), new Vector2(680, 44));
            GameObject derivedBody = Node("Body", derivedFrame.transform);
            Stretch(derivedBody, 20, 20, 76, 20);
            GridLayoutGroup grid = derivedBody.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(340, 70);
            grid.spacing = new Vector2(16, 12);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 2;   // 12 chỉ số phụ = 2 cột × 6 hàng

            Image derivedRow = Img(derivedBody.transform, "DerivedRowTemplate", new Color(1, 1, 1, 0.04f), Rounded);
            TextMeshProUGUI derivedName = Txt(derivedRow.transform, "Name", "HP", 22, TextAlignmentOptions.MidlineLeft);
            Stretch(derivedName.gameObject, 16, 160, 0, 0);
            TextMeshProUGUI derivedValue = Txt(derivedRow.transform, "Value", "0", 24, TextAlignmentOptions.MidlineRight);
            Place(derivedValue.gameObject, MiddleRight, MiddleRight, new Vector2(-80, 0), new Vector2(80, 60));
            TextMeshProUGUI derivedBonus = Txt(derivedRow.transform, "Bonus", "", 18, TextAlignmentOptions.MidlineRight, MutedColor);
            Place(derivedBonus.gameObject, MiddleRight, MiddleRight, new Vector2(-12, 0), new Vector2(70, 60));
            StatRowView derivedView = derivedRow.gameObject.AddComponent<StatRowView>();
            Wire(derivedView, ("nameText", derivedName), ("valueText", derivedValue), ("bonusText", derivedBonus));
            body = derivedBody.transform;
            return derivedView;
        }

        /// <summary>Hộp xác nhận (ví dụ chọn Champion ở phòng đầu). Trước đây dựng tay trong Editor (221d54b).</summary>
        private static ConfirnPanel BuildConfirn(Transform canvas)
        {
            ConfirnPanel panel = Panel<ConfirnPanel>(canvas, "ConfirnPanel", DimColor, pausesGame: true);
            RectTransform window = Window(panel.transform, "Window", new Vector2(900, 460), null);
            TextMeshProUGUI title = Txt(window, "Title", "", 40, TextAlignmentOptions.Center, AccentColor);
            Place(title.gameObject, TopCenter, TopCenter, new Vector2(0, -30), new Vector2(840, 60));
            TextMeshProUGUI message = Txt(window, "Message", "", 28, TextAlignmentOptions.Center);
            Place(message.gameObject, TopCenter, TopCenter, new Vector2(0, -110), new Vector2(820, 180));

            GameObject row = Node("Buttons", window);
            Place(row, BottomCenter, BottomCenter, new Vector2(0, 40), new Vector2(700, 84));
            HLayout(row, 40);
            Button confirm = Btn(row.transform, "ConfirmButton", "Đồng ý", 30, AccentColor);
            Size(confirm, 300, 80);
            Button cancel = Btn(row.transform, "CancelButton", "Hủy", 30);
            Size(cancel, 300, 80);

            Wire(panel, ("tileText", title), ("messText", message), ("confirmButton", confirm), ("cancelButton", cancel));
            return panel;
        }

        private static GameOverPanel BuildGameOver(Transform canvas)
        {
            GameOverPanel panel = Panel<GameOverPanel>(canvas, "GameOverPanel", new Color(0.2f, 0.02f, 0.03f, 0.88f),
                                                       closeOnEscape: false, pausesGame: true);
            TextMeshProUGUI title = Txt(panel.transform, "Title", "BẠN ĐÃ GỤC NGÃ", 96, TextAlignmentOptions.Center, new Color(1f, 0.4f, 0.35f));
            title.fontStyle = FontStyles.Bold;
            Place(title.gameObject, Center, Center, new Vector2(0, 160), new Vector2(1400, 140));
            TextMeshProUGUI subtitle = Txt(panel.transform, "Subtitle", "Hồi sinh ở checkpoint gần nhất hoặc quay về menu.", 30, TextAlignmentOptions.Center, MutedColor);
            Place(subtitle.gameObject, Center, Center, new Vector2(0, 60), new Vector2(1400, 50));

            GameObject row = Node("Buttons", panel.transform);
            Place(row, Center, Center, new Vector2(0, -80), new Vector2(760, 90));
            HLayout(row, 40);
            Button respawn = Btn(row.transform, "RespawnButton", "Hồi sinh", 32, AccentColor);
            Size(respawn, 340, 84);
            Button menu = Btn(row.transform, "MainMenuButton", "Về menu", 32);
            Size(menu, 340, 84);

            Wire(panel, ("respawnButton", respawn), ("mainMenuButton", menu));
            return panel;
        }
    }
}
