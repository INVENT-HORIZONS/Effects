// Frequency response graph: level in dB against frequency, with one curve for each side. The frequency scale is
// logarithmic unless UseLinearScale is called.
using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace Effects.Controls
{
    public sealed class ResponsePlot : Control
    {
        private const double LowHz = 20, HighHz = 20000;
        private const float TopDb = 20, BottomDb = -40;

        private static readonly Color LeftColor = Color.DeepSkyBlue, RightColor = Color.Orange, GridColor = Color.FromArgb(70, 70, 70);

        private Func<double, double>? left, right;
        private double linearMaxHz;         // 0 for the logarithmic scale

        public ResponsePlot()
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

        protected override Size DefaultSize => new(320, 200);

        /// <summary>Each function turns a frequency in Hz into a level in dB. Leave out the right one if both sides are the same.</summary>
        public void SetCurves(Func<double, double> left, Func<double, double>? right)
        {
            this.left = left;
            this.right = right;
            Invalidate();
        }

        /// <summary>Shows 0 to maxHz evenly spaced, with a grid line at every kHz.</summary>
        public void UseLinearScale(double maxHz)
        {
            linearMaxHz = maxHz;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.FromArgb(32, 32, 32));
            DrawGrid(g);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (right != null)
            {
                DrawCurve(g, right, RightColor);
            }
            if (left != null)
            {
                DrawCurve(g, left, LeftColor);
            }
            if (right != null)
            {
                int x = Width - TextRenderer.MeasureText("Right", Font).Width - 4;
                TextRenderer.DrawText(g, "Right", Font, new Point(x, 2), RightColor);
                TextRenderer.DrawText(g, "Left", Font, new Point(x - TextRenderer.MeasureText("Left", Font).Width, 2), LeftColor);
            }
        }

        private void DrawGrid(Graphics g)
        {
            using var pen = new Pen(GridColor);
            for (int db = (int)BottomDb + 20; db < TopDb; db += 20)
            {
                g.DrawLine(pen, 0, Y(db), Width, Y(db));
                TextRenderer.DrawText(g, db + " dB", Font, new Point(0, (int)Y(db)), Color.Gray);
            }
            (int Hz, string Name)[] marks = linearMaxHz > 0
                ? [.. Enumerable.Range(1, (int)Math.Ceiling(linearMaxHz / 1000) - 1).Select(k => (k * 1000, k + " kHz"))]
                : [(100, "100 Hz"), (1000, "1 kHz"), (10000, "10 kHz")];
            foreach ((int hz, string name) in marks)
            {
                float x = X(hz);
                g.DrawLine(pen, x, 0, x, Height);
                Size size = TextRenderer.MeasureText(name, Font);
                TextRenderer.DrawText(g, name, Font, new Point((int)Math.Min(x, Width - size.Width), Height - size.Height), Color.Gray);
            }
        }

        private void DrawCurve(Graphics g, Func<double, double> curve, Color color)
        {
            var points = new PointF[Width + 1];
            for (int i = 0; i < points.Length; i++)
            {
                double hz = linearMaxHz > 0 ? linearMaxHz * i / Width : LowHz * Math.Pow(HighHz / LowHz, (double)i / Width);
                points[i] = new PointF(i, Y((float)Math.Clamp(curve(hz), BottomDb - 5, TopDb + 5)));
            }
            if (points.Length > 1)
            {
                using var pen = new Pen(color, 2);
                g.DrawLines(pen, points);
            }
        }

        private float X(double hz) => (float)(Width * (linearMaxHz > 0 ? hz / linearMaxHz : Math.Log(hz / LowHz) / Math.Log(HighHz / LowHz)));

        private float Y(float db) => Height * (TopDb - db) / (TopDb - BottomDb);
    }
}
