using System;
using UnityEngine;

namespace UIFlow
{
    /// <summary>Tuning knobs for the status icon strips (design/ux/status-effect-icons.md 11, visual-design.md).</summary>
    [CreateAssetMenu(menuName = "UIFlow/Status Icon Config", fileName = "StatusIconConfig")]
    public class StatusIconConfig : ScriptableObject
    {
        [Serializable]
        public struct StripLayout
        {
            public float slotSize;
            public float gap;
            public int slotsPerRow;
            public int rows;
            public float iconSize;
            public float fontSize;
            public bool centered;
        }

        [Header("Layout")]
        [SerializeField] private StripLayout player = new() { slotSize = 44f, gap = 4f, slotsPerRow = 5, rows = 2, iconSize = 32f, fontSize = 16f, centered = false };
        [Tooltip("Canvas units. The enemy world canvas is scaled 0.005, so 48 units = 0.24 world units.")]
        [SerializeField] private StripLayout enemy = new() { slotSize = 48f, gap = 4f, slotsPerRow = 4, rows = 1, iconSize = 32f, fontSize = 18f, centered = true };

        [Header("Colors")]
        [SerializeField] private Color buffFrame = new(0.431f, 0.878f, 0.659f, 1f);
        [SerializeField] private Color debuffFrame = new(0.753f, 0.224f, 0.169f, 1f);
        [SerializeField] private Color backing = new(0.051f, 0.051f, 0.078f, 0.85f);
        [SerializeField] private Color radial = new(0f, 0f, 0f, 0.6f);
        [SerializeField] private Color text = new(0.949f, 0.949f, 0.949f, 1f);
        [SerializeField] private Color highlight = Color.white;

        [Header("Frame sprites (Tools/UI Flow/Status Icons/Generate Frame Sprites)")]
        [SerializeField] private Sprite squareFill;
        [SerializeField] private Sprite chamferFill;
        [SerializeField] private Sprite squareRing;
        [SerializeField] private Sprite chamferRing;
        [SerializeField] private Sprite squareRingThick;
        [SerializeField] private Sprite chamferRingThick;

        [Header("Timing (seconds, 0 = instant)")]
        [SerializeField, Range(1.5f, 5f)] private float expiryWarning = 3f;
        [SerializeField, Range(1f, 2.5f)] private float blinkHz = 2f;
        [SerializeField, Range(0.3f, 0.6f)] private float blinkLowAlpha = 0.45f;
        [SerializeField, Range(0f, 0.3f)] private float appearTime = 0.15f;
        [SerializeField, Range(0f, 0.3f)] private float removeTime = 0.12f;
        [SerializeField, Range(0f, 0.3f)] private float slideTime = 0.1f;
        [SerializeField, Range(0f, 0.3f)] private float pulseTime = 0.2f;
        [SerializeField, Range(1f, 1.3f)] private float pulseScale = 1.15f;
        [SerializeField, Range(0.3f, 1f)] private float appearStartScale = 0.6f;

        [Header("Curves (x = normalized time 0..1)")]
        [Tooltip("Appear scale progress, 0 = appearStartScale, 1 = full size. Default EaseOutBack (overshoot 1.2).")]
        [SerializeField] private AnimationCurve appearCurve = DefaultAppearCurve();
        [Tooltip("Remove fade progress, 0 = opaque, 1 = gone. Default EaseInQuad.")]
        [SerializeField] private AnimationCurve removeCurve = DefaultRemoveCurve();
        [Tooltip("Row slide progress. Default EaseOutCubic.")]
        [SerializeField] private AnimationCurve slideCurve = DefaultSlideCurve();
        [Tooltip("Pulse weight 0..1..0, scale = 1 + (pulseScale - 1) * value. Default up EaseOutQuad to 0.35, down EaseInOutQuad.")]
        [SerializeField] private AnimationCurve pulseCurve = DefaultPulseCurve();
        [SerializeField, Range(0f, 1f)] private float highlightTime = 0.5f;

        [Header("Accessibility")]
        [Tooltip("Stand-in until a Reduced Motion setting exists (spec OQ-5): no scale, slide or blink.")]
        [SerializeField] private bool reducedMotion;
        [SerializeField, Range(0.3f, 1f)] private float reducedMotionExpiryAlpha = 0.7f;

        public StripLayout Player => player;
        public StripLayout Enemy => enemy;
        public Color BuffFrame => buffFrame;
        public Color DebuffFrame => debuffFrame;
        public Color Backing => backing;
        public Color Radial => radial;
        public Color Text => text;
        public Color Highlight => highlight;
        public float ExpiryWarning => expiryWarning;
        public float BlinkHz => blinkHz;
        public float BlinkLowAlpha => blinkLowAlpha;
        public float AppearTime => appearTime;
        public float RemoveTime => removeTime;
        public float SlideTime => slideTime;
        public float PulseTime => pulseTime;
        public float PulseScale => pulseScale;
        public float AppearStartScale => appearStartScale;
        public AnimationCurve AppearCurve => appearCurve;
        public AnimationCurve RemoveCurve => removeCurve;
        public AnimationCurve SlideCurve => slideCurve;
        public AnimationCurve PulseCurve => pulseCurve;

        /// <summary>Evaluates a curve, falling back to linear when it is missing or empty.</summary>
        public static float Evaluate(AnimationCurve curve, float t) => curve != null && curve.length > 0 ? curve.Evaluate(t) : t;

        // Two-key Hermite curves reproduce these cubic / quadratic easings exactly.
        public static AnimationCurve DefaultAppearCurve() => new(new Keyframe(0f, 0f, 4.2f, 4.2f), new Keyframe(1f, 1f, 0f, 0f));
        public static AnimationCurve DefaultRemoveCurve() => new(new Keyframe(0f, 0f, 0f, 0f), new Keyframe(1f, 1f, 2f, 2f));
        public static AnimationCurve DefaultSlideCurve() => new(new Keyframe(0f, 0f, 3f, 3f), new Keyframe(1f, 1f, 0f, 0f));
        public static AnimationCurve DefaultPulseCurve() => new(
            new Keyframe(0f, 0f, 5.714f, 5.714f), new Keyframe(0.35f, 1f, 0f, 0f), new Keyframe(1f, 0f, 0f, 0f));

        private void Reset()
        {
            appearCurve = DefaultAppearCurve();
            removeCurve = DefaultRemoveCurve();
            slideCurve = DefaultSlideCurve();
            pulseCurve = DefaultPulseCurve();
        }
        public float HighlightTime => highlightTime;
        public bool ReducedMotion => reducedMotion;
        public float ReducedMotionExpiryAlpha => reducedMotionExpiryAlpha;

        public Sprite Fill(bool buff) => buff ? squareFill : chamferFill;
        public Sprite Ring(bool buff) => buff ? squareRing : chamferRing;
        public Sprite RingThick(bool buff) => buff ? squareRingThick : chamferRingThick;
        public Color Frame(bool buff) => buff ? buffFrame : debuffFrame;

#if UNITY_EDITOR
        /// <summary>Editor only: the sprite generator menu writes its output here.</summary>
        public void SetFrameSprites(Sprite sqFill, Sprite chFill, Sprite sqRing, Sprite chRing, Sprite sqThick, Sprite chThick)
        {
            squareFill = sqFill;
            chamferFill = chFill;
            squareRing = sqRing;
            chamferRing = chRing;
            squareRingThick = sqThick;
            chamferRingThick = chThick;
        }

        private void OnValidate()
        {
            // Photosensitivity: blink stays under 3 flashes per second (spec 10.3).
            blinkHz = Mathf.Min(blinkHz, 2.5f);
            player.slotsPerRow = Mathf.Max(1, player.slotsPerRow);
            player.rows = Mathf.Max(1, player.rows);
            enemy.slotsPerRow = Mathf.Max(1, enemy.slotsPerRow);
            enemy.rows = Mathf.Max(1, enemy.rows);
        }
#endif
    }
}
