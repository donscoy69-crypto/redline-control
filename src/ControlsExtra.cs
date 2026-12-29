using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace RedlineControl
{
    public class Sparkline : FrameworkElement
    {
        private double[] _values = new double[0];
        private Color _stroke = Palette.GreenColor;
        private double _thickness = 2.0;
        private bool _fill;
        private double _min = double.NaN;
        private double _max = double.NaN;

        public double[] Values { get { return _values; } set { _values = value ?? new double[0]; InvalidateVisual(); } }
        public Color Stroke { get { return _stroke; } set { _stroke = value; InvalidateVisual(); } }
        public double StrokeThickness { get { return _thickness; } set { _thickness = value; InvalidateVisual(); } }
        public bool Fill { get { return _fill; } set { _fill = value; InvalidateVisual(); } }
        public double MinValue { get { return _min; } set { _min = value; InvalidateVisual(); } }
        public double MaxValue { get { return _max; } set { _max = value; InvalidateVisual(); } }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);
            double w = ActualWidth, h = ActualHeight;
            if (w <= 0 || h <= 0 || _values.Length < 2) return;

            double min = double.PositiveInfinity, max = double.NegativeInfinity;
            bool any = false;
            for (int i = 0; i < _values.Length; i++)
            {
                double v = _values[i];
                if (double.IsNaN(v) || double.IsInfinity(v)) continue;
                if (v < min) min = v;
                if (v > max) max = v;
                any = true;
            }
            if (!any) return;
            if (!double.IsNaN(_min)) min = _min;
            if (!double.IsNaN(_max)) max = _max;
            if (max - min < 1e-9) max = min + 1;

            double xStep = w / (_values.Length - 1);
            StreamGeometry geo = new StreamGeometry();
            using (StreamGeometryContext ctx = geo.Open())
            {
                bool started = false;
                for (int i = 0; i < _values.Length; i++)
                {
                    double v = _values[i];
                    if (double.IsNaN(v) || double.IsInfinity(v)) { started = false; continue; }
                    double x = i * xStep;
                    double y = h - 2.0 - (v - min) / (max - min) * (h - 4.0);
                    if (!started) { ctx.BeginFigure(new Point(x, y), false, false); started = true; }
                    else ctx.LineTo(new Point(x, y), true, false);
                }
            }
            geo.Freeze();
            if (_fill)
            {
                StreamGeometry fill = new StreamGeometry();
                using (StreamGeometryContext ctx = fill.Open())
                {
                    bool started = false;
                    for (int i = 0; i < _values.Length; i++)
                    {
                        double v = _values[i];
                        if (double.IsNaN(v) || double.IsInfinity(v)) { started = false; continue; }
                        double x = i * xStep;
                        double y = h - 2.0 - (v - min) / (max - min) * (h - 4.0);
                        if (!started) { ctx.BeginFigure(new Point(x, h), true, true); ctx.LineTo(new Point(x, y), true, false); started = true; }
                        else ctx.LineTo(new Point(x, y), true, false);
                    }
                    ctx.LineTo(new Point((_values.Length - 1) * xStep, h), true, false);
                }
                fill.Freeze();
                LinearGradientBrush fillBrush = new LinearGradientBrush(Palette.A(_stroke, 46).Color, Palette.A(_stroke, 4).Color, 90);
                fillBrush.Freeze();
                dc.DrawGeometry(fillBrush, null, fill);
            }
            Pen pen = new Pen(Palette.B(_stroke), _thickness);
            pen.StartLineCap = PenLineCap.Round;
            pen.EndLineCap = PenLineCap.Round;
            pen.Freeze();
            dc.DrawGeometry(null, pen, geo);
        }
    }

    public class MeterBar : FrameworkElement
    {
        private double _value;
        private Color _fill = Palette.AccentColor;
        private Color _fill2 = Palette.AccentHotColor;
        private Color _track = Color.FromArgb(34, 255, 255, 255);
        public double Value { get { return _value; } set { double v = TelemetryService.Clamp(value, 0, 1); if (Math.Abs(v - _value) > 1e-7) { _value = v; InvalidateVisual(); } } }
        public Color FillColor { get { return _fill; } set { _fill = value; _fill2 = Palette.Mix(value, Colors.White, 0.22); InvalidateVisual(); } }
        public Color FillColor2 { get { return _fill2; } set { _fill2 = value; InvalidateVisual(); } }
        public Color TrackColor { get { return _track; } set { _track = value; InvalidateVisual(); } }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);
            double w = ActualWidth, h = ActualHeight;
            if (w <= 0 || h <= 0) return;
            double th = Math.Min(h, 8);
            double y = (h - th) / 2.0;
            double r = th / 2.0;
            dc.DrawRoundedRectangle(Palette.B(_track), null, new Rect(0, y, w, th), r, r);
            double fw = w * TelemetryService.Clamp(_value, 0, 1);
            if (fw > 0.4)
            {
                LinearGradientBrush g = new LinearGradientBrush(Palette.B(_fill).Color, Palette.B(_fill2).Color, 0);
                g.Freeze();
                dc.DrawRoundedRectangle(g, null, new Rect(0, y, Math.Max(fw, 0.5), th), r, r);
            }
        }
    }

    public class ThreadBars : FrameworkElement
    {
        private double[] _loads = new double[0];
        public double[] Loads { get { return _loads; } set { _loads = value ?? new double[0]; InvalidateVisual(); } }
        public Color AccentColor = Palette.AccentColor;

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);
            double w = ActualWidth, h = ActualHeight;
            int n = _loads.Length;
            if (n <= 0 || w <= 0 || h <= 0) return;
            double gap = 4;
            double bw = (w - gap * (n - 1)) / n;
            if (bw < 1) bw = 1;
            for (int i = 0; i < n; i++)
            {
                double x = i * (bw + gap);
                dc.DrawRoundedRectangle(Palette.A(255, 255, 255, 20), null, new Rect(x, 0, bw, h), 2.5, 2.5);
                double v = TelemetryService.Clamp(_loads[i], 0, 100) / 100.0;
                double fh = Math.Max(0, h * v);
                if (fh > 1)
                {
                    Color c = Palette.Mix(AccentColor, Palette.AmberColor, v > 0.75 ? (v - 0.75) * 3.0 : 0);
                    dc.DrawRoundedRectangle(Palette.B(c), null, new Rect(x, h - fh, bw, fh), Math.Min(2.5, bw / 2), Math.Min(2.5, bw / 2));
                }
            }
        }
    }

    public class ToggleSwitch : FrameworkElement
    {
        private bool _on;
        public event Action<bool> Toggled;
        public Color OnColor = Palette.AccentColor;
        public bool Interactive = true;

        public ToggleSwitch()
        {
            Width = 50;
            Height = 28;
            Cursor = Cursors.Hand;
            Focusable = false;
            SnapsToDevicePixels = true;
        }

        public bool IsOn
        {
            get { return _on; }
            set { if (_on != value) { _on = value; InvalidateVisual(); } }
        }

        public void SetOnSilent(bool value)
        {
            _on = value;
            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);
            double w = ActualWidth, h = ActualHeight;
            if (w <= 0 || h <= 0) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            double th = Math.Min(h, 26);
            Rect r = new Rect((w - 46) / 2.0, (h - th) / 2.0, 46, th);
            double rad = th / 2.0;
            Brush track;
            Brush border;
            if (_on && Interactive)
            {
                track = Palette.Grad(Palette.Mix(OnColor, Colors.White, 0.10), Palette.Mix(OnColor, Colors.Black, 0.08), 0);
                border = Palette.A(OnColor, 150);
            }
            else
            {
                track = Palette.A(255, 255, 255, 24);
                border = Palette.A(255, 255, 255, 44);
            }
            Pen bp = new Pen(border, 1);
            bp.Freeze();
            dc.DrawRoundedRectangle(track, bp, r, rad, rad);
            double kx = _on ? r.Right - th / 2.0 : r.Left + th / 2.0;
            dc.DrawEllipse(Palette.A(0, 0, 0, 50), null, new Point(kx + 0.5, r.Top + th / 2.0 + 1.2), 9.5, 9.5);
            dc.DrawEllipse(Palette.B(_on ? Colors.White : Color.FromRgb(214, 218, 228)), null, new Point(kx, r.Top + th / 2.0), 9.3, 9.3);
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            if (!Interactive) return;
            _on = !_on;
            InvalidateVisual();
            e.Handled = true;
            Action<bool> h = Toggled;
            if (h != null) h(_on);
        }
    }
}
