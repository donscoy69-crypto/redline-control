using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace RedlineControl
{
    public class Backdrop : FrameworkElement
    {
        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);
            double w = ActualWidth, h = ActualHeight;
            if (w <= 0 || h <= 0) return;

            DesktopPalette theme = DesktopPalette.Current;
            Color primary = theme != null ? theme.Primary : Palette.AccentColor;
            Color secondary = theme != null ? theme.Secondary : Palette.VioletColor;
            Color tertiary = theme != null ? theme.Tertiary : Palette.TealColor;
            Color darkBase = theme != null ? theme.DarkBase : Color.FromRgb(8, 9, 12);

            LinearGradientBrush baseBrush = new LinearGradientBrush();
            baseBrush.StartPoint = new Point(0, 0);
            baseBrush.EndPoint = new Point(1, 1);
            baseBrush.GradientStops.Add(new GradientStop(Palette.Mix(darkBase, primary, 0.10), 0));
            baseBrush.GradientStops.Add(new GradientStop(Palette.Mix(darkBase, secondary, 0.07), 0.48));
            baseBrush.GradientStops.Add(new GradientStop(Color.FromRgb(5, 6, 9), 1));
            baseBrush.Freeze();
            dc.DrawRectangle(baseBrush, null, new Rect(0, 0, w, h));

            // Faint wallpaper preview — the panel inherits the desktop mood.
            if (theme != null && theme.ShowWallpaper && theme.WallpaperImage != null)
            {
                double sw = theme.WallpaperImage.PixelWidth;
                double sh = theme.WallpaperImage.PixelHeight;
                if (sw > 0 && sh > 0)
                {
                    double scale = Math.Max(w / sw, h / sh);
                    double dw = sw * scale;
                    double dh = sh * scale;
                    Rect dest = new Rect((w - dw) / 2.0, (h - dh) / 2.0, dw, dh);
                    dc.PushOpacity(0.15);
                    dc.DrawImage(theme.WallpaperImage, dest);
                    dc.Pop();
                }
            }

            // Readability veil over the wallpaper.
            LinearGradientBrush veil = new LinearGradientBrush();
            veil.StartPoint = new Point(0, 0);
            veil.EndPoint = new Point(1, 1);
            veil.GradientStops.Add(new GradientStop(Color.FromArgb(206, darkBase.R, darkBase.G, darkBase.B), 0));
            veil.GradientStops.Add(new GradientStop(Color.FromArgb(232, 7, 8, 12), 0.52));
            veil.GradientStops.Add(new GradientStop(Color.FromArgb(242, 5, 6, 9), 1));
            veil.Freeze();
            dc.DrawRectangle(veil, null, new Rect(0, 0, w, h));

            DrawAmbientGlow(dc, w, h, new Point(0.16, -0.05), 0.48, 0.63, primary, 72);
            DrawAmbientGlow(dc, w, h, new Point(0.86, 1.06), 0.40, 0.55, secondary, 50);
            DrawAmbientGlow(dc, w, h, new Point(1.02, 0.35), 0.36, 0.46, tertiary, 38);
            DrawAmbientGlow(dc, w, h, new Point(0.50, 0.02), 0.34, 0.40, Palette.Mix(primary, secondary, 0.5), 26);
            DrawAmbientGlow(dc, w, h, new Point(0.94, 0.96), 0.42, 0.64, Color.FromRgb(255, 122, 61), 112);
            DrawAmbientGlow(dc, w, h, new Point(0.04, 0.96), 0.36, 0.56, Color.FromRgb(255, 61, 154), 88);
            DrawAmbientGlow(dc, w, h, new Point(0.68, 0.0), 0.32, 0.42, Color.FromRgb(164, 75, 255), 70);

            // Saturated top accent line.
            LinearGradientBrush topAccent = new LinearGradientBrush();
            topAccent.StartPoint = new Point(0, 0);
            topAccent.EndPoint = new Point(1, 0);
            topAccent.GradientStops.Add(new GradientStop(Color.FromArgb(190, primary.R, primary.G, primary.B), 0));
            topAccent.GradientStops.Add(new GradientStop(Color.FromArgb(170, secondary.R, secondary.G, secondary.B), 0.5));
            topAccent.GradientStops.Add(new GradientStop(Color.FromArgb(190, tertiary.R, tertiary.G, tertiary.B), 1));
            topAccent.Freeze();
            dc.DrawRectangle(topAccent, null, new Rect(0, 0, w, 3));

            // Architectural grid, intentionally barely visible.
            Pen gridPen = new Pen(Palette.A(255, 255, 255, 9), 1.0);
            gridPen.Freeze();
            double step = 72;
            for (double x = 36; x < w; x += step) dc.DrawLine(gridPen, new Point(x, 0), new Point(x, h));
            for (double y = 36; y < h; y += step) dc.DrawLine(gridPen, new Point(0, y), new Point(w, y));

            // Diagonal colour strokes in the upper-right corner (brand red + theme hues).
            Pen lineA = new Pen(Palette.A(primary, 46), 1.5);
            Pen lineB = new Pen(Palette.A(secondary, 28), 1.2);
            Pen lineC = new Pen(Palette.A(tertiary, 22), 1.0);
            lineA.Freeze();
            lineB.Freeze();
            lineC.Freeze();
            dc.DrawLine(lineA, new Point(w * 0.72, 0), new Point(w * 0.91, h * 0.26));
            dc.DrawLine(lineA, new Point(w * 0.76, 0), new Point(w * 0.95, h * 0.26));
            dc.DrawLine(lineB, new Point(w * 0.80, 0), new Point(w * 0.99, h * 0.26));
            dc.DrawLine(lineC, new Point(w * 0.64, 0), new Point(w * 0.83, h * 0.26));
        }

        private static void DrawAmbientGlow(DrawingContext dc, double w, double h, Point center,
            double radiusX, double radiusY, Color color, byte alpha)
        {
            RadialGradientBrush glow = new RadialGradientBrush();
            glow.Center = center;
            glow.GradientOrigin = center;
            glow.RadiusX = radiusX;
            glow.RadiusY = radiusY;
            glow.GradientStops.Add(new GradientStop(Color.FromArgb(alpha, color.R, color.G, color.B), 0));
            glow.GradientStops.Add(new GradientStop(Color.FromArgb((byte)(alpha * 0.38), color.R, color.G, color.B), 0.5));
            glow.GradientStops.Add(new GradientStop(Color.FromArgb(0, color.R, color.G, color.B), 1));
            glow.Freeze();
            dc.DrawRectangle(glow, null, new Rect(0, 0, w, h));
        }
    }

    public class ArcGauge : FrameworkElement
    {
        private double _value = double.NaN;
        private double _min = 0;
        private double _max = 100;
        private string _unit = "°C";
        private string _caption = "";
        private string _valueFormat = "0";
        private Color _accent = Palette.AccentColor;
        private Color _trackColor = Color.FromArgb(36, 255, 255, 255);

        public double Value { get { return _value; } set { _value = value; InvalidateVisual(); } }
        public double Min { get { return _min; } set { _min = value; InvalidateVisual(); } }
        public double Max { get { return _max; } set { _max = value; InvalidateVisual(); } }
        public string Unit { get { return _unit; } set { _unit = value ?? ""; InvalidateVisual(); } }
        public string Caption { get { return _caption; } set { _caption = value ?? ""; InvalidateVisual(); } }
        public string ValueFormat { get { return _valueFormat; } set { _valueFormat = value ?? "0"; InvalidateVisual(); } }
        public Color AccentColor { get { return _accent; } set { _accent = value; InvalidateVisual(); } }
        public Color TrackColor { get { return _trackColor; } set { _trackColor = value; InvalidateVisual(); } }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);
            double w = ActualWidth, h = ActualHeight;
            if (w <= 10 || h <= 10) return;
            double dpi = 1.0;
            try { dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip; } catch { }
            double cx = w / 2.0, cy = h / 2.0;
            double size = Math.Min(w, h);
            double thickness = Math.Max(9, size * 0.064);
            double tickSpace = 13;
            double radius = size / 2.0 - thickness / 2.0 - tickSpace;
            if (radius < 10) return;
            double startAngle = 135.0;
            double sweep = 270.0;
            double fraction = (_max > _min) ? (Value - _min) / (_max - _min) : 0;
            bool hasValue = !double.IsNaN(Value);
            fraction = TelemetryService.Clamp(fraction, 0, 1);

            // Ticks around the outer rim.
            for (int i = 0; i <= 36; i++)
            {
                double angle = startAngle + sweep * i / 36.0;
                bool major = i % 9 == 0;
                double inner = radius + thickness / 2.0 + 4;
                double outer = inner + (major ? 5.0 : 2.3);
                Color tc = major ? Color.FromArgb(90, _accent.R, _accent.G, _accent.B) : Color.FromArgb(37, 255, 255, 255);
                Pen tp = new Pen(Palette.B(tc), major ? 1.7 : 1.0);
                tp.StartLineCap = PenLineCap.Round;
                tp.EndLineCap = PenLineCap.Round;
                dc.DrawLine(tp, PointOnCircle(cx, cy, inner, angle), PointOnCircle(cx, cy, outer, angle));
            }

            Pen trackPen = new Pen(Palette.B(_trackColor), thickness);
            trackPen.StartLineCap = PenLineCap.Round;
            trackPen.EndLineCap = PenLineCap.Round;
            StreamGeometry track = BuildArc(cx, cy, radius, startAngle, sweep);
            dc.DrawGeometry(null, trackPen, track);

            if (hasValue && fraction > 0.001)
            {
                StreamGeometry valueArc = BuildArc(cx, cy, radius, startAngle, Math.Max(0.8, sweep * fraction));
                Pen glowPen = new Pen(Palette.A(_accent, 34), thickness + 9);
                glowPen.StartLineCap = PenLineCap.Round;
                glowPen.EndLineCap = PenLineCap.Round;
                dc.DrawGeometry(null, glowPen, valueArc);

                LinearGradientBrush grad = new LinearGradientBrush();
                grad.StartPoint = new Point(0, 1);
                grad.EndPoint = new Point(1, 0);
                grad.GradientStops.Add(new GradientStop(Palette.Mix(_accent, Colors.Black, 0.18), 0));
                grad.GradientStops.Add(new GradientStop(_accent, 0.52));
                grad.GradientStops.Add(new GradientStop(Palette.Mix(_accent, Colors.White, 0.28), 1));
                grad.Freeze();
                Pen valuePen = new Pen(grad, thickness);
                valuePen.StartLineCap = PenLineCap.Round;
                valuePen.EndLineCap = PenLineCap.Round;
                dc.DrawGeometry(null, valuePen, valueArc);

                // A soft inner edge on the lit segment gives the arc a glassy finish.
                Pen innerPen = new Pen(Palette.A(255, 255, 255, 36), Math.Max(1.0, thickness * 0.10));
                innerPen.StartLineCap = PenLineCap.Round;
                innerPen.EndLineCap = PenLineCap.Round;
                StreamGeometry innerArc = BuildArc(cx, cy, radius + thickness * 0.22, startAngle, Math.Max(0.8, sweep * fraction));
                dc.DrawGeometry(null, innerPen, innerArc);
            }

            // Center readout.
            Typeface numberFace = new Typeface(new FontFamily("Bahnschrift"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
            Typeface unitFace = new Typeface(new FontFamily("Bahnschrift"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
            Typeface captionFace = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
            double numberSize = Math.Max(24, size * 0.245);
            double unitSize = Math.Max(11, numberSize * 0.33);
            string numberText = hasValue ? Value.ToString(_valueFormat, Palette.Ru) : "—";
            FormattedText nf = new FormattedText(numberText, Palette.Ru, FlowDirection.LeftToRight, numberFace, numberSize, Palette.Text, dpi);
            FormattedText uf = new FormattedText(_unit, Palette.Ru, FlowDirection.LeftToRight, unitFace, unitSize, Palette.B(Palette.Mix(_accent, Colors.White, 0.10)), dpi);
            FormattedText cf = null;
            if (!string.IsNullOrEmpty(_caption))
                cf = new FormattedText(_caption.ToUpper(Palette.Ru), Palette.Ru, FlowDirection.LeftToRight, captionFace, Math.Max(9.5, size * 0.052), Palette.Muted, dpi);
            double unitGap = string.IsNullOrEmpty(_unit) ? 0 : 3;
            double totalW = nf.WidthIncludingTrailingWhitespace + unitGap + uf.WidthIncludingTrailingWhitespace;
            double nx = cx - totalW / 2.0;
            double ny = cy - numberSize * 0.67;
            dc.DrawText(nf, new Point(nx, ny));
            if (!string.IsNullOrEmpty(_unit))
                dc.DrawText(uf, new Point(nx + nf.WidthIncludingTrailingWhitespace + unitGap, ny + nf.Baseline - uf.Baseline));
            if (cf != null)
            {
                double captionY = ny + nf.Baseline + 8;
                dc.DrawText(cf, new Point(cx - cf.WidthIncludingTrailingWhitespace / 2.0, captionY));
            }
        }

        private static Point PointOnCircle(double cx, double cy, double r, double angleDeg)
        {
            double rad = angleDeg * Math.PI / 180.0;
            return new Point(cx + r * Math.Cos(rad), cy + r * Math.Sin(rad));
        }

        private static StreamGeometry BuildArc(double cx, double cy, double r, double startDeg, double sweepDeg)
        {
            Point p0 = PointOnCircle(cx, cy, r, startDeg);
            Point p1 = PointOnCircle(cx, cy, r, startDeg + sweepDeg);
            StreamGeometry geo = new StreamGeometry();
            using (StreamGeometryContext ctx = geo.Open())
            {
                ctx.BeginFigure(p0, false, false);
                ctx.ArcTo(p1, new Size(r, r), 0, Math.Abs(sweepDeg) > 180, SweepDirection.Clockwise, true, false);
            }
            geo.Freeze();
            return geo;
        }
    }

    public class ChartSeries
    {
        public string Name = "";
        public Color Color = Palette.AccentColor;
        public double[] Values = new double[0];
        public bool Fill;
        public double Thickness = 2.2;
    }

    public class LineChart : FrameworkElement
    {
        private readonly List<ChartSeries> _series = new List<ChartSeries>();
        public int MaxPoints = TelemetryService.HistoryPoints;
        public double Min = 0;
        public double Max = 100;
        public bool AutoMax;
        public double MinAutoMax = 1;
        public double ValueScale = 1.0;
        public string LabelFormat = "{0:0}%";
        public bool ShowTimeline = true;

        private double _reveal = 1.0;
        private bool _revealPending = true;
        private bool _animating;
        private DateTime _animStart;

        public LineChart()
        {
            IsVisibleChanged += delegate(object sender, DependencyPropertyChangedEventArgs e)
            {
                if ((bool)e.NewValue)
                {
                    _revealPending = true;
                    StartRevealIfReady();
                }
            };
            Unloaded += delegate
            {
                if (_animating)
                {
                    CompositionTarget.Rendering -= OnRendering;
                    _animating = false;
                }
            };
        }

        private void StartRevealIfReady()
        {
            if (!IsVisible) return;
            bool hasData = false;
            foreach (ChartSeries s in _series)
            {
                if (s.Values != null && s.Values.Length > 1) { hasData = true; break; }
            }
            if (!hasData) return;
            _revealPending = false;
            _reveal = 0;
            _animStart = DateTime.UtcNow;
            if (!_animating)
            {
                _animating = true;
                CompositionTarget.Rendering += OnRendering;
            }
            InvalidateVisual();
        }

        private void OnRendering(object sender, EventArgs e)
        {
            double elapsed = (DateTime.UtcNow - _animStart).TotalSeconds;
            double p = elapsed / 1.15;
            if (p >= 1.0)
            {
                _reveal = 1.0;
                _animating = false;
                CompositionTarget.Rendering -= OnRendering;
            }
            else
            {
                _reveal = p * p * (3.0 - 2.0 * p);
            }
            InvalidateVisual();
        }

        public void AddSeries(string name, Color color, bool fill = false, double thickness = 2.2)
        {
            ChartSeries s = new ChartSeries();
            s.Name = name;
            s.Color = color;
            s.Fill = fill;
            s.Thickness = thickness;
            _series.Add(s);
            InvalidateVisual();
        }

        public void SetValues(int index, double[] values)
        {
            if (index < 0 || index >= _series.Count) return;
            _series[index].Values = values ?? new double[0];
            if (_revealPending) StartRevealIfReady();
            InvalidateVisual();
        }

        public void SetColor(int index, Color color)
        {
            if (index < 0 || index >= _series.Count) return;
            _series[index].Color = color;
            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);
            double w = ActualWidth, h = ActualHeight;
            if (w < 60 || h < 40) return;
            double dpi = 1.0;
            try { dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip; } catch { }
            double padL = 42, padR = 10, padT = 10, padB = ShowTimeline ? 22 : 10;
            double plotW = w - padL - padR;
            double plotH = h - padT - padB;
            if (plotW < 20 || plotH < 20) return;
            Rect plot = new Rect(padL, padT, plotW, plotH);
            double min = Min;
            double max = Max;
            if (AutoMax)
            {
                double highest = 0;
                foreach (ChartSeries s in _series)
                {
                    if (s.Values == null) continue;
                    foreach (double raw in s.Values)
                    {
                        if (double.IsNaN(raw) || double.IsInfinity(raw)) continue;
                        double v = raw * ValueScale;
                        if (v > highest) highest = v;
                    }
                }
                highest = Math.Max(highest, MinAutoMax);
                max = Ui.NiceCeil(highest * 1.14);
                min = 0;
            }
            if (max <= min) max = min + 1;
            Typeface labelFace = new Typeface(new FontFamily("Bahnschrift"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
            Pen gridPen = new Pen(Palette.A(255, 255, 255, 13), 1.0);
            gridPen.Freeze();
            for (int i = 0; i <= 4; i++)
            {
                double y = plot.Top + plot.Height * i / 4.0;
                dc.DrawLine(gridPen, new Point(plot.Left, Math.Round(y) + 0.5), new Point(plot.Right, Math.Round(y) + 0.5));
                double val = max - (max - min) * i / 4.0;
                string lab = string.Format(Palette.Ru, LabelFormat, val);
                FormattedText ft = new FormattedText(lab, Palette.Ru, FlowDirection.LeftToRight, labelFace, 11.0, Palette.Dim, dpi);
                dc.DrawText(ft, new Point(plot.Left - 8 - ft.WidthIncludingTrailingWhitespace, y - ft.Height / 2.0));
            }
            Pen vgrid = new Pen(Palette.A(255, 255, 255, 8), 1.0);
            vgrid.DashStyle = new DashStyle(new double[] { 2, 5 }, 0);
            vgrid.Freeze();
            for (int i = 1; i <= 2; i++)
            {
                double x = plot.Left + plot.Width * i / 3.0;
                dc.DrawLine(vgrid, new Point(x, plot.Top), new Point(x, plot.Bottom));
            }
            if (ShowTimeline)
            {
                string[] times = new string[] { "−90 с", "−60 с", "−30 с", "сейчас" };
                for (int i = 0; i < 4; i++)
                {
                    FormattedText tf = new FormattedText(times[i], Palette.Ru, FlowDirection.LeftToRight, labelFace, 10.5, Palette.Dim, dpi);
                    double tx;
                    if (i == 0) tx = plot.Left;
                    else if (i == 3) tx = plot.Right - tf.WidthIncludingTrailingWhitespace;
                    else tx = plot.Left + plot.Width * i / 3.0 - tf.WidthIncludingTrailingWhitespace / 2.0;
                    dc.DrawText(tf, new Point(tx, plot.Bottom + 7));
                }
            }
            dc.PushClip(new RectangleGeometry(new Rect(plot.Left - 2, plot.Top - 6, plot.Width + 4, plot.Height + 12)));
            foreach (ChartSeries s in _series)
            {
                DrawSeries(dc, s, plot, min, max);
            }
            dc.Pop();
        }

        private void DrawSeries(DrawingContext dc, ChartSeries s, Rect plot, double min, double max)
        {
            if (s.Values == null || s.Values.Length == 0) return;
            int n = s.Values.Length;
            int denom = Math.Max(1, MaxPoints - 1);
            double dx = plot.Width / denom;
            List<Point> segment = new List<Point>();
            for (int i = 0; i <= n; i++)
            {
                bool valid = i < n;
                double v = 0;
                Point pt = new Point();
                if (valid)
                {
                    double raw = s.Values[i];
                    if (double.IsNaN(raw) || double.IsInfinity(raw)) valid = false;
                    else
                    {
                        v = raw * ValueScale;
                        double x = plot.Right - (n - 1 - i) * dx;
                        double frac = TelemetryService.Clamp((v - min) / (max - min), 0, 1);
                        double y = plot.Bottom - plot.Height * frac;
                        pt = new Point(x, y);
                    }
                }
                if (valid) segment.Add(pt);
                else
                {
                    if (segment.Count > 0) DrawSegment(dc, s, plot, segment);
                    segment = new List<Point>();
                }
            }
        }

        private void DrawSegment(DrawingContext dc, ChartSeries s, Rect plot, List<Point> pts)
        {
            if (pts.Count == 0) return;
            pts = SmoothDisplayPoints(pts);

            // Progressive left-to-right drawing: reveal only the first part of the
            // series while the entrance animation is running.
            List<Point> visible = pts;
            if (_reveal < 0.999 && pts.Count >= 2)
            {
                double f = 1.0 + (pts.Count - 1) * Math.Max(0.0, _reveal);
                int full = Math.Min(pts.Count, (int)Math.Floor(f));
                double frac = f - Math.Floor(f);
                visible = new List<Point>();
                for (int i = 0; i < full; i++) visible.Add(pts[i]);
                if (frac > 0.001 && full < pts.Count)
                {
                    Point a = pts[full - 1];
                    Point b = pts[full];
                    visible.Add(new Point(a.X + (b.X - a.X) * frac, a.Y + (b.Y - a.Y) * frac));
                }
            }
            if (visible.Count == 0) return;

            if (s.Fill && visible.Count >= 2)
            {
                StreamGeometry area = new StreamGeometry();
                using (StreamGeometryContext ctx = area.Open())
                {
                    ctx.BeginFigure(new Point(visible[0].X, plot.Bottom + 1), true, true);
                    ctx.LineTo(visible[0], false, false);
                    AddSmoothBezier(ctx, visible);
                    ctx.LineTo(new Point(visible[visible.Count - 1].X, plot.Bottom + 1), false, false);
                }
                area.Freeze();
                LinearGradientBrush fill = new LinearGradientBrush(Color.FromArgb(68, s.Color.R, s.Color.G, s.Color.B), Color.FromArgb(0, s.Color.R, s.Color.G, s.Color.B), 90);
                fill.Freeze();
                dc.DrawGeometry(fill, null, area);
            }
            if (visible.Count >= 2)
            {
                StreamGeometry line = new StreamGeometry();
                using (StreamGeometryContext ctx = line.Open())
                {
                    ctx.BeginFigure(visible[0], false, false);
                    AddSmoothBezier(ctx, visible);
                }
                line.Freeze();
                Pen pen = new Pen(Palette.B(s.Color), s.Thickness);
                pen.LineJoin = PenLineJoin.Round;
                pen.StartLineCap = PenLineCap.Round;
                pen.EndLineCap = PenLineCap.Round;
                pen.Freeze();
                dc.DrawGeometry(null, pen, line);
            }
            Point last = visible[visible.Count - 1];
            dc.DrawEllipse(Palette.A(s.Color, 42), null, last, 6.5, 6.5);
            dc.DrawEllipse(Palette.B(s.Color), null, last, 2.7, 2.7);
        }

        private static List<Point> SmoothDisplayPoints(List<Point> pts)
        {
            if (pts.Count < 5) return pts;
            double[] kernel = new double[] { 0.06, 0.24, 0.40, 0.24, 0.06 };
            List<Point> smoothed = new List<Point>(pts.Count);
            smoothed.Add(pts[0]);
            for (int i = 1; i < pts.Count - 1; i++)
            {
                double sum = 0, weight = 0;
                for (int k = -2; k <= 2; k++)
                {
                    int idx = i + k;
                    if (idx < 0 || idx >= pts.Count) continue;
                    double w = kernel[k + 2];
                    sum += pts[idx].Y * w;
                    weight += w;
                }
                smoothed.Add(new Point(pts[i].X, weight > 0 ? sum / weight : pts[i].Y));
            }
            smoothed.Add(pts[pts.Count - 1]);
            return smoothed;
        }

        private static void AddSmoothBezier(StreamGeometryContext ctx, List<Point> pts)
        {
            if (pts.Count < 2) return;
            const double tension = 1.0;
            for (int i = 0; i < pts.Count - 1; i++)
            {
                Point p0 = pts[Math.Max(i - 1, 0)];
                Point p1 = pts[i];
                Point p2 = pts[i + 1];
                Point p3 = pts[Math.Min(i + 2, pts.Count - 1)];
                Point c1 = new Point(
                    p1.X + (p2.X - p0.X) * tension / 6.0,
                    p1.Y + (p2.Y - p0.Y) * tension / 6.0);
                Point c2 = new Point(
                    p2.X - (p3.X - p1.X) * tension / 6.0,
                    p2.Y - (p3.Y - p1.Y) * tension / 6.0);
                ctx.BezierTo(c1, c2, p2, true, true);
            }
        }
    }
}
