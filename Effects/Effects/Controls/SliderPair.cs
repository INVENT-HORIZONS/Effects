// Joins a slider and a number box that show the same value, so that moving either one updates the other.
namespace Effects.Controls
{
    internal sealed class SliderPair
    {
        private readonly TrackBar slider;
        private readonly NumericUpDown number;
        private readonly Action<float> changed;
        private readonly bool logarithmic;
        private bool syncing;       // true while one control is being matched to the other

        /// <param name="logarithmic">Each equal movement of the slider multiplies the value, instead of adding to it.</param>
        /// <param name="changed">Called with every new value, and once now with the starting value in the number box.</param>
        public SliderPair(TrackBar slider, NumericUpDown number, bool logarithmic, Action<float> changed)
        {
            this.slider = slider;
            this.number = number;
            this.logarithmic = logarithmic;
            this.changed = changed;
            Number_ValueChanged(null, EventArgs.Empty);
            slider.ValueChanged += Slider_ValueChanged;
            number.ValueChanged += Number_ValueChanged;
        }

        private double Minimum => (double)number.Minimum;
        private double Maximum => (double)number.Maximum;

        private void Slider_ValueChanged(object? sender, EventArgs e)
        {
            if (!syncing)
            {
                double travel = (double)slider.Value / slider.Maximum;
                double value = logarithmic ? Minimum * Math.Pow(Maximum / Minimum, travel) : Minimum + (Maximum - Minimum) * travel;
                syncing = true;
                number.Value = Math.Clamp(Math.Round((decimal)value, number.DecimalPlaces), number.Minimum, number.Maximum);
                syncing = false;
                changed((float)number.Value);
            }
        }

        private void Number_ValueChanged(object? sender, EventArgs e)
        {
            if (!syncing)
            {
                double value = (double)number.Value;
                double travel = logarithmic ? Math.Log(value / Minimum) / Math.Log(Maximum / Minimum) : (value - Minimum) / (Maximum - Minimum);
                syncing = true;
                slider.Value = Math.Clamp((int)Math.Round(travel * slider.Maximum), 0, slider.Maximum);
                syncing = false;
                changed((float)value);
            }
        }
    }
}
