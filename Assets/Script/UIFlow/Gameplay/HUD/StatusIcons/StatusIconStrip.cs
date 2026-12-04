using System;
using System.Collections.Generic;
using UnityEngine;

namespace UIFlow
{
    /// <summary>
    /// Fixed-slot status icon strip (player HUD or enemy world canvas). Change events only set flags; one rebuild
    /// per frame reads a snapshot through the source delegate. Per-frame work runs only while a slot is visible.
    /// Fed by an adapter: PlayerStatusStrip (IPlayerDataProvider) or EnemyStatusStrip (IStatusFeed).
    /// </summary>
    public class StatusIconStrip : MonoBehaviour
    {
        private const int MaxQueuedPulses = 8;

        [SerializeField] private StatusIconConfig config;
        [SerializeField] private bool useEnemyLayout;
        [Tooltip("Row-major: rows x slotsPerRow icon slots.")]
        [SerializeField] private StatusIconSlot[] slots;
        [Tooltip("One '+N' chip per row.")]
        [SerializeField] private StatusIconSlot[] chips;

        private readonly List<StatusIconData> _buffer = new(16);
        private readonly int[] _pulseIds = new int[MaxQueuedPulses];
        private StatusStripModel _model;
        private StatusIconConfig.StripLayout _layout;
        private Func<List<StatusIconData>, int> _source;
        private int _pulseCount;
        private int _visibleCount;
        private bool _dirty;
        private bool _clearFirst;
        private bool _valid;

        private void Awake()
        {
            _valid = config != null && slots != null && chips != null;
            if (!_valid)
            {
                Debug.LogError($"[StatusIconStrip] {name}: config or slots not wired; run the UI Flow builder.", this);
                enabled = false;
                return;
            }
            _layout = useEnemyLayout ? config.Enemy : config.Player;
            int rows = Mathf.Min(_layout.rows, chips.Length);
            int perRow = rows > 0 ? Mathf.Min(_layout.slotsPerRow, slots.Length / rows) : 0;
            if (rows <= 0 || perRow <= 0)
            {
                Debug.LogError($"[StatusIconStrip] {name}: slot arrays do not match the config layout.", this);
                _valid = false;
                enabled = false;
                return;
            }
            _layout.rows = rows;
            _layout.slotsPerRow = perRow;
            _model = new StatusStripModel(rows, perRow);
            ApplyLayout();
            ResetAll();
        }

        /// <summary>Snapshot source: fills the buffer with the live statuses and returns the count.</summary>
        public void SetSource(Func<List<StatusIconData>, int> source)
        {
            _source = source;
            _dirty = true;
        }

        /// <summary>Event handler for StatusesChanged. Only sets flags: safe inside the receiver's update loop.</summary>
        public void HandleChange(StatusChangeKind kind, StatusIconData data)
        {
            if (kind == StatusChangeKind.Cleared) _clearFirst = true;
            else if (kind == StatusChangeKind.Refreshed && _pulseCount < MaxQueuedPulses) _pulseIds[_pulseCount++] = data.Id;
            _dirty = true;
        }

        public void MarkDirty() => _dirty = true;

        /// <summary>Hides every slot at once, no animation (disable, pool release, unbind).</summary>
        public void ResetAll()
        {
            if (!_valid) return;
            for (int i = 0; i < slots.Length; i++) if (slots[i] != null) slots[i].HideImmediate();
            for (int i = 0; i < chips.Length; i++) if (chips[i] != null) chips[i].HideImmediate();
            _visibleCount = 0;
            _pulseCount = 0;
            _clearFirst = false;
            _dirty = true;
        }

        private void LateUpdate()
        {
            float now = Time.time;
            if (_dirty) Rebuild(now);
            if (_visibleCount == 0) return;

            int visible = 0;
            for (int i = 0; i < slots.Length; i++) if (slots[i] != null && slots[i].Tick(now, config)) visible++;
            for (int i = 0; i < chips.Length; i++) if (chips[i] != null && chips[i].Tick(now, config)) visible++;
            _visibleCount = visible;
        }

        private void Rebuild(float now)
        {
            _dirty = false;
            if (_clearFirst)
            {
                _clearFirst = false;
                for (int i = 0; i < slots.Length; i++) if (slots[i] != null) slots[i].HideImmediate();
                for (int i = 0; i < chips.Length; i++) if (chips[i] != null) chips[i].HideImmediate();
            }

            if (_source != null) _source(_buffer);
            else _buffer.Clear();
            _model.Assign(_buffer);

            for (int row = 0; row < _model.Rows; row++) RebuildRow(row, now);

            for (int p = 0; p < _pulseCount; p++)
            {
                StatusIconSlot slot = FindSlot(_pulseIds[p]);
                if (slot != null) slot.Pulse(now, config);
            }
            _pulseCount = 0;

            _visibleCount = 0;
            for (int i = 0; i < slots.Length; i++) if (slots[i] != null && !slots[i].IsHidden) _visibleCount++;
            for (int i = 0; i < chips.Length; i++) if (chips[i] != null && !chips[i].IsHidden) _visibleCount++;
        }

        private void RebuildRow(int row, float now)
        {
            int perRow = _model.SlotsPerRow;
            int first = row * perRow;
            int iconCount = _model.GetIconCount(row);
            int overflow = _model.GetOverflow(row);
            int displayed = iconCount + (overflow > 0 ? 1 : 0);

            bool faded = false;
            for (int s = first; s < first + perRow; s++)
            {
                StatusIconSlot slot = slots[s];
                if (slot == null || slot.IsHidden || slot.IsRemoving) continue;
                if (RowContains(row, iconCount, slot.Id)) continue;
                // Still alive but pushed out by the "+N" chip: vanish at once so it never sits under the chip.
                if (IsAlive(slot.Id)) slot.HideImmediate();
                else
                {
                    slot.BeginRemove(now, config);
                    faded |= !slot.IsHidden;
                }
            }
            // Fade first, then the remaining icons slide left (spec 4.2).
            float slideDelay = faded ? config.RemoveTime : 0f;

            for (int k = 0; k < iconCount; k++)
            {
                StatusIconData data = _model.GetIcon(row, k);
                float x = SlotX(k, displayed);
                StatusIconSlot slot = FindSlotInRow(first, perRow, data.Id);
                if (slot != null)
                {
                    slot.ShowStatus(data, now, config);
                    slot.SlideTo(x, now, config, slideDelay);
                    continue;
                }
                slot = FreeSlotInRow(first, perRow);
                if (slot == null) continue;
                slot.SetX(x);
                slot.SetY(RowY(row));
                slot.ShowStatus(data, now, config);
            }

            StatusIconSlot chip = row < chips.Length ? chips[row] : null;
            if (chip == null) return;
            if (overflow > 0)
            {
                bool wasHidden = chip.IsHidden;
                chip.ShowChip(overflow, _model.GetOverflowIsBuff(row), now, config);
                if (wasHidden)
                {
                    chip.SetX(SlotX(iconCount, displayed));
                    chip.SetY(RowY(row));
                }
                else chip.SlideTo(SlotX(iconCount, displayed), now, config, slideDelay);
            }
            else if (!chip.IsHidden) chip.BeginRemove(now, config);
        }

        private bool IsAlive(int id)
        {
            for (int i = 0; i < _buffer.Count; i++) if (_buffer[i].Id == id) return true;
            return false;
        }

        private bool RowContains(int row, int iconCount, int id)
        {
            for (int k = 0; k < iconCount; k++) if (_model.GetIcon(row, k).Id == id) return true;
            return false;
        }

        private StatusIconSlot FindSlotInRow(int first, int perRow, int id)
        {
            for (int s = first; s < first + perRow; s++)
            {
                StatusIconSlot slot = slots[s];
                if (slot != null && !slot.IsHidden && !slot.IsRemoving && slot.Id == id) return slot;
            }
            return null;
        }

        private StatusIconSlot FreeSlotInRow(int first, int perRow)
        {
            for (int s = first; s < first + perRow; s++) if (slots[s] != null && slots[s].IsHidden) return slots[s];
            for (int s = first; s < first + perRow; s++)
            {
                if (slots[s] != null && slots[s].IsRemoving)
                {
                    slots[s].HideImmediate();
                    return slots[s];
                }
            }
            return null;
        }

        private StatusIconSlot FindSlot(int id)
        {
            if (id == 0) return null;
            for (int i = 0; i < slots.Length; i++)
            {
                StatusIconSlot slot = slots[i];
                if (slot != null && !slot.IsHidden && !slot.IsRemoving && slot.Id == id) return slot;
            }
            return null;
        }

        private float StripWidth => _layout.slotsPerRow * _layout.slotSize + (_layout.slotsPerRow - 1) * _layout.gap;

        private float SlotX(int index, int displayed)
        {
            float step = _layout.slotSize + _layout.gap;
            float start = _layout.centered ? (StripWidth - (displayed * _layout.slotSize + (displayed - 1) * _layout.gap)) * 0.5f : 0f;
            return start + _layout.slotSize * 0.5f + index * step;
        }

        private float RowY(int row) => -(_layout.slotSize * 0.5f) - row * (_layout.slotSize + _layout.gap);

        private void ApplyLayout()
        {
            RectTransform rect = (RectTransform)transform;
            float height = _layout.rows * _layout.slotSize + (_layout.rows - 1) * _layout.gap;
            rect.sizeDelta = new Vector2(StripWidth, height);
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] == null) continue;
                slots[i].ApplyLayout(_layout.slotSize, _layout.iconSize, _layout.fontSize, config);
                slots[i].SetY(RowY(i / Mathf.Max(1, _layout.slotsPerRow)));
            }
            for (int i = 0; i < chips.Length; i++)
            {
                if (chips[i] == null) continue;
                chips[i].ApplyLayout(_layout.slotSize, _layout.iconSize, _layout.fontSize, config);
                chips[i].SetY(RowY(i));
            }
        }
    }
}
