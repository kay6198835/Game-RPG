using System.Collections.Generic;

namespace UIFlow
{
    /// <summary>
    /// Pure slot assignment for a status icon strip (design/ux/status-effect-icons.md 4.2):
    /// two or more rows = debuffs in row 0, buffs in row 1; one row = debuffs then buffs. Insertion order is kept.
    /// A row that overflows shows (capacity - 1) icons and a "+N" chip in its last slot.
    /// </summary>
    public class StatusStripModel
    {
        private readonly StatusIconData[] _slots;
        private readonly int[] _iconCount;
        private readonly int[] _overflow;
        private readonly bool[] _overflowIsBuff;

        public int Rows { get; }
        public int SlotsPerRow { get; }

        public StatusStripModel(int rows, int slotsPerRow)
        {
            Rows = rows < 1 ? 1 : rows;
            SlotsPerRow = slotsPerRow < 1 ? 1 : slotsPerRow;
            _slots = new StatusIconData[Rows * SlotsPerRow];
            _iconCount = new int[Rows];
            _overflow = new int[Rows];
            _overflowIsBuff = new bool[Rows];
        }

        /// <summary>None stays hidden until DEC-015; Duration &lt;= 0 has no time to show.</summary>
        public static bool IsShown(in StatusIconData data) => data.Type != StatusType.None && data.Duration > 0f;

        public int GetIconCount(int row) => _iconCount[row];

        public int GetOverflow(int row) => _overflow[row];

        /// <summary>Polarity of the first hidden entry: the chip takes that frame.</summary>
        public bool GetOverflowIsBuff(int row) => _overflowIsBuff[row];

        public StatusIconData GetIcon(int row, int index) => _slots[row * SlotsPerRow + index];

        public void Assign(IReadOnlyList<StatusIconData> statuses)
        {
            for (int row = 0; row < Rows; row++)
            {
                _iconCount[row] = 0;
                _overflow[row] = 0;
                _overflowIsBuff[row] = false;
            }

            int debuffs = Count(statuses, false);
            int buffs = Count(statuses, true);

            if (Rows >= 2)
            {
                int debuffShown = Shown(debuffs);
                Place(0, statuses, false, debuffShown);
                _overflow[0] = debuffs - debuffShown;

                int buffShown = Shown(buffs);
                Place(1, statuses, true, buffShown);
                _overflow[1] = buffs - buffShown;
                _overflowIsBuff[1] = true;
                return;
            }

            int total = debuffs + buffs;
            int shown = Shown(total);
            int debuffPlaced = Place(0, statuses, false, shown);
            Place(0, statuses, true, shown - debuffPlaced);
            _overflow[0] = total - shown;
            _overflowIsBuff[0] = debuffPlaced >= debuffs;
        }

        private int Shown(int total) => total <= SlotsPerRow ? total : SlotsPerRow - 1;

        private int Place(int row, IReadOnlyList<StatusIconData> statuses, bool wantBuff, int limit)
        {
            int placed = 0;
            int start = row * SlotsPerRow + _iconCount[row];
            for (int i = 0; i < statuses.Count && placed < limit; i++)
            {
                StatusIconData data = statuses[i];
                if (!IsShown(data) || data.Type.IsBuff() != wantBuff) continue;
                _slots[start + placed] = data;
                placed++;
            }
            _iconCount[row] += placed;
            return placed;
        }

        private static int Count(IReadOnlyList<StatusIconData> statuses, bool wantBuff)
        {
            int count = 0;
            for (int i = 0; i < statuses.Count; i++)
            {
                StatusIconData data = statuses[i];
                if (IsShown(data) && data.Type.IsBuff() == wantBuff) count++;
            }
            return count;
        }
    }
}
