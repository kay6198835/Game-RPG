using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UIFlow
{
    /// <summary>One status icon (or the "+N" chip). Display only; driven by StatusIconStrip, never by itself.</summary>
    public class StatusIconSlot : MonoBehaviour
    {
        private enum Phase { Hidden, Appearing, Shown, Removing }

        [SerializeField] private CanvasGroup group;
        [SerializeField] private Image backing;
        [SerializeField] private Image icon;
        [SerializeField] private Image radial;
        [SerializeField] private TextMeshProUGUI label;
        [SerializeField] private Image ring;
        [SerializeField] private Image ringThick;
        [SerializeField] private Image highlight;

        private static readonly Dictionary<int, string> FallbackLetters = new();
        private static bool _missingSpriteLogged;
#if UNITY_EDITOR
        private static readonly HashSet<int> WarnedMissingIcon = new();
#endif

        private RectTransform _rect;
        private Phase _phase = Phase.Hidden;
        private float _phaseStart;
        private float _endTime;
        private float _duration;
        private bool _isChip;
        private bool _ringFallback;
        private float _pulseStart = -1f;
        private float _highlightUntil;
        private float _slideFrom;
        private float _slideTo;
        private float _slideStart = -1f;
        private float _lastFill = -1f;
        private float _lastAlpha = -1f;
        private float _lastScale = -1f;
        private bool _expiryShown;
        private bool _highlightShown;

        public int Id { get; private set; }
        public bool IsHidden => _phase == Phase.Hidden;
        public bool IsRemoving => _phase == Phase.Removing;
        public bool IsChip => _isChip;

        private RectTransform Rect => _rect != null ? _rect : _rect = (RectTransform)transform;

        /// <summary>Sizes the slot and its layers from the strip layout. Called once by the strip.</summary>
        public void ApplyLayout(float slotSize, float iconSize, float fontSize, StatusIconConfig config)
        {
            Rect.sizeDelta = new Vector2(slotSize, slotSize);
            if (icon != null) icon.rectTransform.sizeDelta = new Vector2(iconSize, iconSize);
            if (label != null)
            {
                label.fontSize = fontSize;
                label.enableAutoSizing = false;
                label.color = config.Text;
            }
            if (backing != null) backing.color = config.Backing;
            if (radial != null) radial.color = config.Radial;
            if (highlight != null) highlight.color = config.Highlight;
        }

        public void SetX(float x)
        {
            _slideStart = -1f;
            _slideTo = x;
            Vector2 position = Rect.anchoredPosition;
            Rect.anchoredPosition = new Vector2(x, position.y);
        }

        public void SetY(float y)
        {
            Vector2 position = Rect.anchoredPosition;
            Rect.anchoredPosition = new Vector2(position.x, y);
        }

        public void SlideTo(float x, float now, StatusIconConfig config, float delay = 0f)
        {
            if (Mathf.Approximately(x, _slideTo) && _slideStart < 0f) return;
            if (config.ReducedMotion || config.SlideTime <= 0f)
            {
                SetX(x);
                return;
            }
            _slideFrom = Rect.anchoredPosition.x;
            _slideTo = x;
            _slideStart = now + delay;
        }

        /// <summary>Binds a new status, or only updates the times when the Id is already shown here.</summary>
        public void ShowStatus(in StatusIconData data, float now, StatusIconConfig config)
        {
            if (Id == data.Id && !_isChip && _phase != Phase.Hidden && _phase != Phase.Removing)
            {
                _endTime = data.EndTime;
                _duration = data.Duration;
                return;
            }

            Id = data.Id;
            _isChip = false;
            _endTime = data.EndTime;
            _duration = data.Duration;
            ApplyFrame(data.Type.IsBuff(), config);

            if (icon != null)
            {
                icon.sprite = data.Icon;
                icon.enabled = data.Icon != null;
            }
            if (label != null)
            {
                label.enabled = data.Icon == null;
                if (data.Icon == null) label.SetText(FallbackFor(data.Type));
            }
            if (radial != null) radial.enabled = true;
#if UNITY_EDITOR
            if (data.Icon == null && WarnedMissingIcon.Add((int)data.Type))
                Debug.LogWarning($"[StatusIconSlot] StatusType {data.Type} has no Icon sprite; showing the two-letter fallback.");
#endif
            Appear(now, config);
        }

        public void ShowChip(int hiddenCount, bool isBuff, float now, StatusIconConfig config)
        {
            bool wasVisible = _phase == Phase.Shown || _phase == Phase.Appearing;
            Id = 0;
            _isChip = true;
            _duration = 0f;
            ApplyFrame(isBuff, config);
            if (icon != null) icon.enabled = false;
            if (radial != null) radial.enabled = false;
            if (label != null)
            {
                label.enabled = true;
                label.SetText("+{0}", hiddenCount);
            }
            if (!wasVisible) Appear(now, config);
        }

        /// <summary>Same-key reapply: pulse (or a static highlight with Reduced Motion). The radial resets by itself.</summary>
        public void Pulse(float now, StatusIconConfig config)
        {
            if (config.ReducedMotion || config.PulseTime <= 0f) _highlightUntil = now + config.HighlightTime;
            else _pulseStart = now;
        }

        public void BeginRemove(float now, StatusIconConfig config)
        {
            if (_phase == Phase.Hidden || _phase == Phase.Removing) return;
            if (config.ReducedMotion || config.RemoveTime <= 0f)
            {
                HideImmediate();
                return;
            }
            _phase = Phase.Removing;
            _phaseStart = now;
        }

        public void HideImmediate()
        {
            _phase = Phase.Hidden;
            Id = 0;
            _isChip = false;
            _pulseStart = -1f;
            _slideStart = -1f;
            _highlightUntil = 0f;
            _lastFill = -1f;
            _lastAlpha = -1f;
            _lastScale = -1f;
            _expiryShown = false;
            _highlightShown = false;
            if (ringThick != null) ringThick.enabled = false;
            if (highlight != null) highlight.enabled = false;
            if (gameObject.activeSelf) gameObject.SetActive(false);
        }

        /// <summary>Per-frame update while visible. Returns false once hidden. No allocation.</summary>
        public bool Tick(float now, StatusIconConfig config)
        {
            if (_phase == Phase.Hidden) return false;

            float alpha = 1f;
            float scale = 1f;

            if (_phase == Phase.Appearing)
            {
                float t = (now - _phaseStart) / config.AppearTime;
                if (t >= 1f) _phase = Phase.Shown;
                else
                {
                    scale = Mathf.LerpUnclamped(config.AppearStartScale, 1f, StatusIconConfig.Evaluate(config.AppearCurve, t));
                    alpha = EaseOutQuad(t);
                }
            }
            else if (_phase == Phase.Removing)
            {
                float t = (now - _phaseStart) / config.RemoveTime;
                if (t >= 1f)
                {
                    HideImmediate();
                    return false;
                }
                alpha = 1f - Mathf.Clamp01(StatusIconConfig.Evaluate(config.RemoveCurve, t));
            }

            if (_pulseStart >= 0f)
            {
                float t = (now - _pulseStart) / config.PulseTime;
                if (t >= 1f) _pulseStart = -1f;
                else scale *= 1f + (config.PulseScale - 1f) * StatusIconConfig.Evaluate(config.PulseCurve, t);
            }

            if (_slideStart >= 0f && now >= _slideStart)
            {
                float t = (now - _slideStart) / config.SlideTime;
                float x = t >= 1f ? _slideTo : Mathf.LerpUnclamped(_slideFrom, _slideTo, StatusIconConfig.Evaluate(config.SlideCurve, t));
                if (t >= 1f) _slideStart = -1f;
                Vector2 position = Rect.anchoredPosition;
                Rect.anchoredPosition = new Vector2(x, position.y);
            }

            if (!_isChip && _duration > 0f)
            {
                float remaining = _endTime - now;
                float fill = 1f - Mathf.Clamp01(remaining / _duration);
                if (radial != null && Mathf.Abs(fill - _lastFill) > 0.002f)
                {
                    radial.fillAmount = fill;
                    _lastFill = fill;
                }

                bool expiring = remaining <= config.ExpiryWarning;
                if (expiring != _expiryShown) SetExpiry(expiring);
                if (expiring)
                {
                    if (config.ReducedMotion) alpha *= config.ReducedMotionExpiryAlpha;
                    else
                    {
                        float mid = (1f + config.BlinkLowAlpha) * 0.5f;
                        float amplitude = (1f - config.BlinkLowAlpha) * 0.5f;
                        // Phase anchored to the warning start, so the blink begins at full alpha (no jump).
                        float sinceWarning = now - (_endTime - config.ExpiryWarning);
                        alpha *= mid + amplitude * Mathf.Cos(2f * Mathf.PI * config.BlinkHz * sinceWarning);
                    }
                }
            }

            bool highlighted = now < _highlightUntil && highlight != null && highlight.sprite != null;
            if (highlighted != _highlightShown && highlight != null)
            {
                highlight.enabled = highlighted;
                _highlightShown = highlighted;
            }

            if (Mathf.Abs(alpha - _lastAlpha) > 0.004f)
            {
                group.alpha = alpha;
                _lastAlpha = alpha;
            }
            if (Mathf.Abs(scale - _lastScale) > 0.001f)
            {
                transform.localScale = new Vector3(scale, scale, 1f);
                _lastScale = scale;
            }
            return true;
        }

        private void Appear(float now, StatusIconConfig config)
        {
            if (!gameObject.activeSelf) gameObject.SetActive(true);
            _lastFill = -1f;
            _lastAlpha = -1f;
            _lastScale = -1f;
            _pulseStart = -1f;
            _expiryShown = true;
            SetExpiry(false);
            if (config.ReducedMotion || config.AppearTime <= 0f)
            {
                _phase = Phase.Shown;
                return;
            }
            _phase = Phase.Appearing;
            _phaseStart = now;
            group.alpha = 0f;
            transform.localScale = new Vector3(config.AppearStartScale, config.AppearStartScale, 1f);
        }

        private void ApplyFrame(bool isBuff, StatusIconConfig config)
        {
            Color frame = config.Frame(isBuff);
            Sprite fill = config.Fill(isBuff);
            Sprite thin = config.Ring(isBuff);
            Sprite thick = config.RingThick(isBuff);
            _ringFallback = thin == null;
            if ((fill == null || thin == null || thick == null) && !_missingSpriteLogged)
            {
                _missingSpriteLogged = true;
                Debug.LogError("[StatusIconSlot] StatusIconConfig is missing frame sprites; run Tools/UI Flow/Status Icons/Generate Frame Sprites + Config.");
            }

            if (backing != null)
            {
                if (fill != null) backing.sprite = fill;
                backing.color = config.Backing;
            }
            if (radial != null && fill != null) radial.sprite = fill;
            if (ring != null)
            {
                ring.sprite = thin;
                ring.color = frame;
                ring.enabled = !_ringFallback;
            }
            if (ringThick != null)
            {
                ringThick.sprite = thick;
                ringThick.color = frame;
            }
            if (highlight != null)
            {
                highlight.sprite = thin;
                if (thin == null) highlight.enabled = false;
            }
        }

        private void SetExpiry(bool expiring)
        {
            _expiryShown = expiring;
            bool thickAvailable = ringThick != null && ringThick.sprite != null;
            if (ringThick != null) ringThick.enabled = expiring && thickAvailable;
            if (ring != null) ring.enabled = !_ringFallback && !(expiring && thickAvailable);
        }

        private static string FallbackFor(StatusType type)
        {
            int key = (int)type;
            if (FallbackLetters.TryGetValue(key, out string letters)) return letters;
            string name = type.ToString();
            letters = (name.Length > 2 ? name.Substring(0, 2) : name).ToUpperInvariant();
            FallbackLetters[key] = letters;
            return letters;
        }

        private static float EaseOutQuad(float t) => 1f - (1f - t) * (1f - t);

    }
}
