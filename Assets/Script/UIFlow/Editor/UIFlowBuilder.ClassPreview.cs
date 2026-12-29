using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UIFlow.EditorTools.UIKit;

namespace UIFlow.EditorTools
{
    /// <summary>
    /// Màn xem trước class (ClassPreviewPanel). Prefab chỉ được tạo khi chưa có file, nên chỉnh tay trong
    /// Prefab Mode không bị ghi đè. Muốn dựng lại từ code: xóa prefab rồi chạy lại menu.
    /// </summary>
    public static partial class UIFlowBuilder
    {
        public const string ClassPreviewPrefabPath = "Assets/Prefab/UIFlow/ClassPreviewPanel.prefab";
        private const int AbilitySlotCount = 4;

        /// <summary>
        /// Thêm panel vào scene GameplayUI có sẵn và nối vào GameplayUIController. Không đụng UI khác.
        /// GameplayUI được mở song song rồi đóng lại, nên scene đang mở trong Editor giữ nguyên.
        /// </summary>
        [MenuItem("Tools/UI Flow/Add Class Preview Panel")]
        public static void AddClassPreviewPanel()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("[UIFlowBuilder] Thoát Play Mode trước khi thêm ClassPreviewPanel.");
                return;
            }

            Scene previousActive = SceneManager.GetActiveScene();
            Scene scene = SceneManager.GetSceneByPath(GameplayUIPath);
            bool alreadyOpen = scene.isLoaded;
            if (alreadyOpen && scene.isDirty)
            {
                Debug.LogError("[UIFlowBuilder] GameplayUI đang có thay đổi chưa lưu. Lưu scene rồi chạy lại menu.");
                return;
            }
            if (!alreadyOpen) scene = EditorSceneManager.OpenScene(GameplayUIPath, OpenSceneMode.Additive);

            try
            {
                SceneManager.SetActiveScene(scene);   // Canvas tạm khi dựng prefab nằm ở đây, không rơi vào scene khác
                GameplayUIController controller = null;
                foreach (GameObject root in scene.GetRootGameObjects())
                {
                    controller = root.GetComponentInChildren<GameplayUIController>(true);
                    if (controller != null) break;
                }
                if (controller == null)
                {
                    Debug.LogError("[UIFlowBuilder] GameplayUI không có GameplayUIController; chưa thêm panel.");
                    return;
                }

                ClassPreviewPanel panel = controller.GetComponentInChildren<ClassPreviewPanel>(true);
                if (panel == null) panel = PlaceClassPreviewPanel(controller.transform);
                Wire(controller, ("classPreviewPanel", panel));
                EditorSceneManager.MarkSceneDirty(scene);
                bool saved = EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();
                if (saved) Debug.Log("[UIFlowBuilder] Đã thêm ClassPreviewPanel vào GameplayUI.");
                else Debug.LogError("[UIFlowBuilder] Không lưu được GameplayUI.");
            }
            finally
            {
                if (previousActive.IsValid() && previousActive.isLoaded) SceneManager.SetActiveScene(previousActive);
                if (!alreadyOpen) EditorSceneManager.CloseScene(scene, true);
            }
        }

        private static ClassPreviewPanel PlaceClassPreviewPanel(Transform canvas)
        {
            ClassPreviewPanel prefab = AssetDatabase.LoadAssetAtPath<ClassPreviewPanel>(ClassPreviewPrefabPath);
            if (prefab == null) prefab = BuildClassPreviewPrefab();
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab.gameObject, canvas);
            Stretch(instance);
            return instance.GetComponent<ClassPreviewPanel>();
        }

        private static ClassPreviewPanel BuildClassPreviewPrefab()
        {
            Canvas temp = ScreenCanvas("TempCanvas", 0);
            ClassPreviewPanel panel = Panel<ClassPreviewPanel>(temp.transform, "ClassPreviewPanel", DimColor, pausesGame: true);
            RectTransform window = Window(panel.transform, "Window", new Vector2(1500, 940), null);

            TextMeshProUGUI className = Txt(window, "ClassName", "", 48, TextAlignmentOptions.Left, AccentColor);
            Place(className.gameObject, TopLeft, TopLeft, new Vector2(40, -24), new Vector2(1000, 64));

            // ── Trái: animation. Nhân vật chỉ chiếm khoảng 40% ô sprite 256x256 → phóng to ảnh rồi cắt theo khung.
            Image frame = Img(window, "PreviewFrame", new Color(0f, 0f, 0f, 0.35f), Rounded);
            Place(frame.gameObject, TopLeft, TopLeft, new Vector2(40, -104), new Vector2(560, 480));
            frame.gameObject.AddComponent<RectMask2D>();
            Image preview = Img(frame.transform, "Preview", Color.white);
            preview.preserveAspect = true;
            Place(preview.gameObject, Center, Center, Vector2.zero, new Vector2(900, 900));

            // ── Phải: mô tả, chỉ số, gợi ý
            TextMeshProUGUI description = Txt(window, "Description", "", 26, TextAlignmentOptions.TopLeft);
            Place(description.gameObject, TopLeft, TopLeft, new Vector2(640, -104), new Vector2(820, 100));

            Image stats = Img(window, "Stats", new Color(0f, 0f, 0f, 0.25f), Rounded);
            Place(stats.gameObject, TopLeft, TopLeft, new Vector2(640, -214), new Vector2(820, 270));
            TextMeshProUGUI primaryNames = StatColumn(stats.transform, "PrimaryNames", 24, 130, TextAlignmentOptions.TopLeft, MutedColor);
            TextMeshProUGUI primaryValues = StatColumn(stats.transform, "PrimaryValues", 160, 100, TextAlignmentOptions.TopRight, TextColor);
            TextMeshProUGUI derivedNames = StatColumn(stats.transform, "DerivedNames", 340, 300, TextAlignmentOptions.TopLeft, MutedColor);
            TextMeshProUGUI derivedValues = StatColumn(stats.transform, "DerivedValues", 650, 146, TextAlignmentOptions.TopRight, TextColor);

            TextMeshProUGUI tip = Txt(window, "Tip", "", 26, TextAlignmentOptions.TopLeft, AccentColor);
            Place(tip.gameObject, TopLeft, TopLeft, new Vector2(640, -498), new Vector2(820, 86));

            // ── Dưới: tab và danh sách kỹ năng
            Button attackTab = Btn(window, "AttackTab", "Tấn công", 28);
            Place(attackTab.gameObject, TopLeft, TopLeft, new Vector2(40, -604), new Vector2(270, 60));
            Button abilityTab = Btn(window, "AbilityTab", "Kỹ năng", 28);
            Place(abilityTab.gameObject, TopLeft, TopLeft, new Vector2(330, -604), new Vector2(270, 60));

            GameObject group = Node("Abilities", window);
            Place(group, TopLeft, TopLeft, new Vector2(40, -684), new Vector2(1420, 130));
            Button[] buttons = new Button[AbilitySlotCount];
            Image[] icons = new Image[AbilitySlotCount];
            TMP_Text[] labels = new TMP_Text[AbilitySlotCount];
            for (int i = 0; i < AbilitySlotCount; i++)
            {
                buttons[i] = Btn(group.transform, "Ability" + i, "", 18);
                Place(buttons[i].gameObject, TopLeft, TopLeft, new Vector2(i * 142, 0), new Vector2(134, 130));
                icons[i] = Img(buttons[i].transform, "Icon", Color.white);
                icons[i].preserveAspect = true;
                Place(icons[i].gameObject, TopCenter, TopCenter, new Vector2(0, -8), new Vector2(72, 72));
                TextMeshProUGUI label = buttons[i].GetComponentInChildren<TextMeshProUGUI>();
                Stretch(label.gameObject, 4, 4, 82, 4);
                label.enableAutoSizing = true;
                label.fontSizeMin = 12;
                label.fontSizeMax = 18;
                labels[i] = label;
            }
            TextMeshProUGUI abilityName = Txt(group.transform, "AbilityName", "", 28, TextAlignmentOptions.TopLeft, AccentColor);
            Place(abilityName.gameObject, TopLeft, TopLeft, new Vector2(600, 0), new Vector2(820, 40));
            TextMeshProUGUI abilityDescription = Txt(group.transform, "AbilityDescription", "", 24, TextAlignmentOptions.TopLeft);
            Place(abilityDescription.gameObject, TopLeft, TopLeft, new Vector2(600, -44), new Vector2(820, 86));

            Vector2 bottomRight = new(1f, 0f);
            Button choose = Btn(window, "ChooseButton", "Chọn", 30, AccentColor);
            Place(choose.gameObject, bottomRight, bottomRight, new Vector2(-40, 32), new Vector2(260, 76));
            Button back = Btn(window, "BackButton", "Quay lại", 30);
            Place(back.gameObject, bottomRight, bottomRight, new Vector2(-320, 32), new Vector2(260, 76));

            Wire(panel, ("previewImage", preview), ("nameText", className), ("descriptionText", description), ("tipText", tip),
                 ("primaryNamesText", primaryNames), ("primaryValuesText", primaryValues),
                 ("derivedNamesText", derivedNames), ("derivedValuesText", derivedValues),
                 ("attackTabButton", attackTab), ("abilityTabButton", abilityTab), ("abilityGroup", group),
                 ("abilityButtons", buttons), ("abilityIcons", icons), ("abilityLabels", labels),
                 ("abilityNameText", abilityName), ("abilityDescriptionText", abilityDescription),
                 ("chooseButton", choose), ("backButton", back));

            SetLayerRecursive(panel.gameObject);
            panel.transform.SetParent(null, false);
            Object.DestroyImmediate(temp.gameObject);
            return SavePrefab(panel.gameObject, ClassPreviewPrefabPath).GetComponent<ClassPreviewPanel>();
        }

        private static TextMeshProUGUI StatColumn(Transform parent, string name, float x, float width,
                                                  TextAlignmentOptions align, Color color)
        {
            TextMeshProUGUI text = Txt(parent, name, "", 24, align, color);
            text.enableWordWrapping = false;
            text.lineSpacing = 16;
            Place(text.gameObject, TopLeft, TopLeft, new Vector2(x, -16), new Vector2(width, 244));
            return text;
        }
    }
}
