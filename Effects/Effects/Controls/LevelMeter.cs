// Two-bar (left and right) level meter, from -60 dB to full scale. The bars jump up at once and fall back slowly.
using System.ComponentModel;

namespace Effects.Controls
{
    public sealed class LevelMeter : Control
    {
        private const float FloorDb = -60f;
        private const float FallDbPerUpdate = 1.5f;
        private const float WarningDb = -12f, DangerDb = -3f;

        private readonly float[] levelDb = [FloorDb, FloorDb];

        public LevelMeter()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Selectable, false);
            TabStop = false;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new bool TabStop
        {
            get => base.TabStop;
            set => base.TabStop = value;
        }

        protected override Size DefaultSize => new(300, 24);

        /// <summary>Call regularly with the highest level (0..1) since the last call.</summary>
        public void SetPeaks(float left, float right)
        {
            bool changed = Update(0, left);
            changed |= Update(1, right);
            if (changed)
            {
                Invalidate();
            }
        }

        public void Reset()
        {
            levelDb[0] = levelDb[1] = FloorDb;
            Invalidate();
        }

        private bool Update(int bar, float peak)
        {
            float db = peak > 0 ? Math.Clamp(20 * MathF.Log10(peak), FloorDb, 0f) : FloorDb;
            float shown = Math.Max(db, Math.Max(FloorDb, levelDb[bar] - FallDbPerUpdate));
            bool changed = shown != levelDb[bar];
            levelDb[bar] = shown;
            return changed;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Color.FromArgb(32, 32, 32));
            int barHeight = (Height - 3) / 2;
            for (int bar = 0; bar < levelDb.Length; bar++)
            {
                int top = 1 + bar * (barHeight + 1);
                DrawZone(e.Graphics, Brushes.LimeGreen, top, barHeight, FloorDb, Math.Min(levelDb[bar], WarningDb));
                DrawZone(e.Graphics, Brushes.Gold, top, barHeight, WarningDb, Math.Min(levelDb[bar], DangerDb));
                DrawZone(e.Graphics, Brushes.Red, top, barHeight, DangerDb, levelDb[bar]);
            }
        }

        private void DrawZone(Graphics graphics, Brush brush, int top, int height, float fromDb, float toDb)
        {
            if (toDb > fromDb)
            {
                float left = X(fromDb);
                graphics.FillRectangle(brush, left, top, X(toDb) - left, height);
            }
        }

        private float X(float db) => 1 + (Width - 2) * (db - FloorDb) / -FloorDb;
    }
}
