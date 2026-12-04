using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static UIFlow.EditorTools.UIKit;

namespace UIFlow.EditorTools
{
    /// <summary>
    /// Status effect icon strips (design/ux/status-effect-icons.md, production/ui/status-effect-icons/visual-design.md):
    /// generated frame sprites, the StatusIconConfig asset, the player strip (called from BuildHud) and an
    /// idempotent patch that adds the enemy strip to EnemyPrefab.
    /// </summary>
    public static partial class UIFlowBuilder
    {
        public const string StatusIconConfigPath = "Assets/SO/UIFlow/StatusIconConfig.asset";
        public const string StatusSpriteFolder = "Assets/UI/Generated/Status";
        public const string EnemyPrefabPath = "Assets/Prefab/Enemy/EnemyPrefab.prefab";
        private const string EnemyStripName = "StatusStrip";
        private const int StatusSpriteSize = 64;
        private const float StatusChamferLeg = 12f;
        private const float StatusRingThin = 4f;
        private const float StatusRingThick = 9f;
        private const int EnemyStripSortingOrder = 10;
        private const float EnemyStripGap = 4f;

        [MenuItem("Tools/UI Flow/Status Icons/Generate Frame Sprites + Config")]
        public static void GenerateStatusAssetsMenu()
        {
            StatusIconConfig config = EnsureStatusIconConfig(forceSprites: true);
            Selection.activeObject = config;
            Debug.Log($"[UIFlowBuilder] Status frame sprites in {StatusSpriteFolder}, config at {StatusIconConfigPath}.");
        }

        [MenuItem("Tools/UI Flow/Status Icons/Add Strip To Enemy Prefab")]
        public static void AddEnemyStatusStripMenu()
        {
            StatusIconConfig config = EnsureStatusIconConfig(forceSprites: false);
            GameObject root = PrefabUtility.LoadPrefabContents(EnemyPrefabPath);
            try
            {
                EntityUIController uiController = root.GetComponentInChildren<EntityUIController>(true);
                Canvas canvas = uiController != null ? uiController.GetComponentInChildren<Canvas>(true) : null;
                if (canvas == null)
                {
                    Debug.LogError("[UIFlowBuilder] EnemyPrefab has no EntityUIController with a child Canvas; strip not added.");
                    return;
                }
                if (canvas.transform.Find(EnemyStripName) != null)
                {
                    Debug.Log("[UIFlowBuilder] EnemyPrefab already has a status strip; nothing changed.");
                    return;
                }

                Vector2 anchor = EnemyStripAnchor(canvas);
                StatusIconStrip strip = BuildStatusStrip(canvas.transform, EnemyStripName, config, enemy: true, canvas.gameObject.layer);
                RectTransform rect = Rect(strip);
                rect.anchorMin = rect.anchorMax = Center;
                rect.pivot = new Vector2(0.5f, 1f);
                rect.anchoredPosition = anchor;

                Canvas stripCanvas = strip.gameObject.AddComponent<Canvas>();
                stripCanvas.overrideSorting = true;
                stripCanvas.sortingOrder = EnemyStripSortingOrder;

                EnemyStatusStrip adapter = strip.gameObject.AddComponent<EnemyStatusStrip>();
                Wire(adapter, ("strip", strip));

                PrefabUtility.SaveAsPrefabAsset(root, EnemyPrefabPath);
                Debug.Log("[UIFlowBuilder] Added Canvas/" + EnemyStripName + " to " + EnemyPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        /// <summary>Player strip under StatusTopLeft, top-left at position (StatusTopLeft space).</summary>
        private static StatusIconStrip BuildPlayerStatusStrip(Transform statusTopLeft, Vector2 position)
        {
            StatusIconConfig config = EnsureStatusIconConfig(forceSprites: false);
            StatusIconStrip strip = BuildStatusStrip(statusTopLeft, "StatusIconStrip", config, enemy: false, LayerMask.NameToLayer("UI"));
            StatusIconConfig.StripLayout layout = config.Player;
            Place(strip.gameObject, TopLeft, TopLeft, position, StripSize(layout));
            // Own canvas: the per-frame radial and blink writes rebuild only this batch, not the whole HUD.
            strip.gameObject.AddComponent<Canvas>();
            strip.gameObject.AddComponent<PlayerStatusStrip>();
            return strip;
        }

        private static StatusIconStrip BuildStatusStrip(Transform parent, string name, StatusIconConfig config, bool enemy, int layer)
        {
            StatusIconConfig.StripLayout layout = enemy ? config.Enemy : config.Player;
            GameObject root = Node(name, parent);
            root.layer = layer;
            Rect(root).sizeDelta = StripSize(layout);

            StatusIconSlot[] slots = new StatusIconSlot[layout.rows * layout.slotsPerRow];
            for (int i = 0; i < slots.Length; i++)
                slots[i] = BuildStatusSlot(root.transform, $"Row{i / layout.slotsPerRow}_Slot{i % layout.slotsPerRow}", config, layout, layer);
            StatusIconSlot[] chips = new StatusIconSlot[layout.rows];
            for (int row = 0; row < chips.Length; row++)
                chips[row] = BuildStatusSlot(root.transform, $"Row{row}_Chip", config, layout, layer);

            StatusIconStrip strip = root.AddComponent<StatusIconStrip>();
            Wire(strip, ("config", config), ("useEnemyLayout", enemy), ("slots", slots), ("chips", chips));
            return strip;
        }

        private static StatusIconSlot BuildStatusSlot(Transform parent, string name, StatusIconConfig config,
                                                      StatusIconConfig.StripLayout layout, int layer)
        {
            GameObject root = Node(name, parent);
            Place(root, TopLeft, Center, Vector2.zero, new Vector2(layout.slotSize, layout.slotSize));
            CanvasGroup group = root.AddComponent<CanvasGroup>();
            group.interactable = false;
            group.blocksRaycasts = false;

            Image backing = Img(root.transform, "Backing", config.Backing, config.Fill(true));
            Stretch(backing.gameObject);
            Image icon = Img(root.transform, "Icon", Color.white);
            Place(icon.gameObject, Center, Center, Vector2.zero, new Vector2(layout.iconSize, layout.iconSize));
            icon.preserveAspect = true;
            icon.enabled = false;

            Image radial = Img(root.transform, "Radial", config.Radial, config.Fill(true) != null ? config.Fill(true) : White);
            Stretch(radial.gameObject);
            radial.type = Image.Type.Filled;
            radial.fillMethod = Image.FillMethod.Radial360;
            radial.fillOrigin = (int)Image.Origin360.Top;
            radial.fillClockwise = true;
            radial.fillAmount = 0f;

            TextMeshProUGUI label = Txt(root.transform, "Label", "", layout.fontSize, TextAlignmentOptions.Center, config.Text);
            Stretch(label.gameObject);
            label.fontStyle = FontStyles.Bold;
            label.enableWordWrapping = false;
            label.enableAutoSizing = false;

            Image ring = Img(root.transform, "Ring", config.BuffFrame, config.Ring(true));
            Stretch(ring.gameObject);
            Image ringThick = Img(root.transform, "RingThick", config.BuffFrame, config.RingThick(true));
            Stretch(ringThick.gameObject);
            ringThick.enabled = false;
            Image highlight = Img(root.transform, "Highlight", config.Highlight, config.Ring(true));
            Stretch(highlight.gameObject);
            highlight.enabled = false;

            foreach (Transform child in root.GetComponentsInChildren<Transform>(true)) child.gameObject.layer = layer;

            StatusIconSlot slot = root.AddComponent<StatusIconSlot>();
            Wire(slot, ("group", group), ("backing", backing), ("icon", icon), ("radial", radial), ("label", label),
                 ("ring", ring), ("ringThick", ringThick), ("highlight", highlight));
            root.SetActive(false);
            return slot;
        }

        private static Vector2 StripSize(StatusIconConfig.StripLayout layout) => new(
            layout.slotsPerRow * layout.slotSize + (layout.slotsPerRow - 1) * layout.gap,
            layout.rows * layout.slotSize + (layout.rows - 1) * layout.gap);

        /// <summary>Centre-bottom of the enemy HP slider, in canvas space, minus the gap.</summary>
        private static Vector2 EnemyStripAnchor(Canvas canvas)
        {
            Slider slider = canvas.GetComponentInChildren<Slider>(true);
            if (slider == null) return new Vector2(0f, -EnemyStripGap);
            Vector3[] corners = new Vector3[4];
            ((RectTransform)slider.transform).GetWorldCorners(corners);
            Vector3 bottomLeft = canvas.transform.InverseTransformPoint(corners[0]);
            Vector3 bottomRight = canvas.transform.InverseTransformPoint(corners[3]);
            return new Vector2((bottomLeft.x + bottomRight.x) * 0.5f, bottomLeft.y - EnemyStripGap);
        }

        private static StatusIconConfig EnsureStatusIconConfig(bool forceSprites)
        {
            StatusIconConfig config = AssetDatabase.LoadAssetAtPath<StatusIconConfig>(StatusIconConfigPath);
            if (config == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(StatusIconConfigPath));
                config = ScriptableObject.CreateInstance<StatusIconConfig>();
                AssetDatabase.CreateAsset(config, StatusIconConfigPath);
                forceSprites = true;
            }
            if (forceSprites || config.Fill(true) == null || config.Fill(false) == null)
            {
                config.SetFrameSprites(
                    StatusSprite("StatusSquare_Fill", false, 0f),
                    StatusSprite("StatusChamfer_Fill", true, 0f),
                    StatusSprite("StatusSquare_Ring", false, StatusRingThin),
                    StatusSprite("StatusChamfer_Ring", true, StatusRingThin),
                    StatusSprite("StatusSquare_RingThick", false, StatusRingThick),
                    StatusSprite("StatusChamfer_RingThick", true, StatusRingThick));
                EditorUtility.SetDirty(config);
                AssetDatabase.SaveAssets();
            }
            return config;
        }

        /// <summary>64x64 white shape, 4x4 supersampled. ring = 0 gives a solid fill.</summary>
        private static Sprite StatusSprite(string fileName, bool chamfer, float ring)
        {
            string path = $"{StatusSpriteFolder}/{fileName}.png";
            Directory.CreateDirectory(StatusSpriteFolder);
            int size = StatusSpriteSize;
            float leg = chamfer ? StatusChamferLeg : 0f;
            Texture2D texture = new(size, size, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[size * size];
            const int samples = 4;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int hits = 0;
                    for (int sy = 0; sy < samples; sy++)
                    {
                        for (int sx = 0; sx < samples; sx++)
                        {
                            float px = x + (sx + 0.5f) / samples;
                            float py = y + (sy + 0.5f) / samples;
                            bool outer = InsideShape(px, py, size, 0f, leg);
                            bool inner = ring > 0f && InsideShape(px, py, size, ring, leg);
                            if (outer && !inner) hits++;
                        }
                    }
                    pixels[y * size + x] = new Color(1f, 1f, 1f, hits / (float)(samples * samples));
                }
            }
            texture.SetPixels(pixels);
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);

            TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.spritePixelsPerUnit = 100f;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        /// <summary>Square (leg 0) or octagon inset by inset px; a 45-degree edge moves inward by inset * sqrt(2).</summary>
        private static bool InsideShape(float px, float py, float size, float inset, float leg)
        {
            float min = inset;
            float max = size - inset;
            if (px < min || px > max || py < min || py > max) return false;
            if (leg <= 0f) return true;
            float cut = leg + inset * 1.41421356f;
            return px + py >= cut
                && (size - px) + py >= cut
                && px + (size - py) >= cut
                && (size - px) + (size - py) >= cut;
        }
    }
}
