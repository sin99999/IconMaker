using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace IconMaker;

public sealed class ColorPickerControl : FrameworkElement
{
    private const int SatWidth = 180;
    private const int SatHeight = 120;
    private const int HueWidth = 18;
    private double _hue;
    private double _sat = 1;
    private double _val = 1;
    private bool _dragSat;
    private bool _dragHue;

    public ColorPickerControl()
    {
        Width = SatWidth + 10 + HueWidth;
        Height = SatHeight;
        SnapsToDevicePixels = true;
    }

    public event Action<byte, byte, byte>? ColorChanged;

    public void SetRgb(byte r, byte g, byte b)
    {
        RgbToHsv(r, g, b, out _hue, out _sat, out _val);
        InvalidateVisual();
    }

    protected override void OnRender(DrawingContext dc)
    {
        var sat = new WriteableBitmap(SatWidth, SatHeight, 96, 96, PixelFormats.Bgra32, null);
        byte[] satPixels = new byte[SatWidth * SatHeight * 4];
        for (int y = 0; y < SatHeight; y++)
        {
            double v = 1.0 - y / (double)(SatHeight - 1);
            for (int x = 0; x < SatWidth; x++)
            {
                double s = x / (double)(SatWidth - 1);
                HsvToRgb(_hue, s, v, out byte r, out byte g, out byte bl);
                int i = (y * SatWidth + x) * 4;
                satPixels[i] = bl;
                satPixels[i + 1] = g;
                satPixels[i + 2] = r;
                satPixels[i + 3] = 255;
            }
        }

        sat.WritePixels(new Int32Rect(0, 0, SatWidth, SatHeight), satPixels, SatWidth * 4, 0);
        dc.DrawImage(sat, new Rect(0, 0, SatWidth, SatHeight));

        var hue = new WriteableBitmap(HueWidth, SatHeight, 96, 96, PixelFormats.Bgra32, null);
        byte[] huePixels = new byte[HueWidth * SatHeight * 4];
        for (int y = 0; y < SatHeight; y++)
        {
            double h = 360.0 * y / (SatHeight - 1);
            HsvToRgb(h, 1, 1, out byte r, out byte g, out byte bl);
            for (int x = 0; x < HueWidth; x++)
            {
                int i = (y * HueWidth + x) * 4;
                huePixels[i] = bl;
                huePixels[i + 1] = g;
                huePixels[i + 2] = r;
                huePixels[i + 3] = 255;
            }
        }

        hue.WritePixels(new Int32Rect(0, 0, HueWidth, SatHeight), huePixels, HueWidth * 4, 0);
        dc.DrawImage(hue, new Rect(SatWidth + 10, 0, HueWidth, SatHeight));

        var mark = new Pen(Brushes.White, 1.5);
        double sx = _sat * (SatWidth - 1);
        double sy = (1 - _val) * (SatHeight - 1);
        dc.DrawEllipse(null, mark, new Point(sx, sy), 5, 5);
        dc.DrawEllipse(null, new Pen(Brushes.Black, 1), new Point(sx, sy), 6, 6);
        double hy = _hue / 360.0 * (SatHeight - 1);
        dc.DrawRectangle(null, new Pen(Brushes.White, 2), new Rect(SatWidth + 8, hy - 2, HueWidth + 4, 4));
    }

    protected override HitTestResult HitTestCore(PointHitTestParameters hitTestParameters)
        => new PointHitTestResult(this, hitTestParameters.HitPoint);

    protected override void OnMouseDown(MouseButtonEventArgs e)
    {
        base.OnMouseDown(e);
        CaptureMouse();
        Point p = e.GetPosition(this);
        _dragHue = p.X >= SatWidth + 8;
        _dragSat = !_dragHue;
        Apply(p);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (e.LeftButton == MouseButtonState.Pressed && IsMouseCaptured)
        {
            Apply(e.GetPosition(this));
        }
    }

    protected override void OnMouseUp(MouseButtonEventArgs e)
    {
        base.OnMouseUp(e);
        _dragSat = false;
        _dragHue = false;
        ReleaseMouseCapture();
    }

    private void Apply(Point p)
    {
        if (_dragHue)
        {
            _hue = Math.Clamp(p.Y / (SatHeight - 1), 0, 1) * 360;
        }

        if (_dragSat)
        {
            _sat = Math.Clamp(p.X / (SatWidth - 1), 0, 1);
            _val = 1 - Math.Clamp(p.Y / (SatHeight - 1), 0, 1);
        }

        HsvToRgb(_hue, _sat, _val, out byte r, out byte g, out byte b);
        InvalidateVisual();
        ColorChanged?.Invoke(r, g, b);
    }

    private static void HsvToRgb(double h, double s, double v, out byte r, out byte g, out byte b)
    {
        double c = v * s;
        double x = c * (1 - Math.Abs(h / 60 % 2 - 1));
        double m = v - c;
        double rr, gg, bb;
        if (h < 60) { rr = c; gg = x; bb = 0; }
        else if (h < 120) { rr = x; gg = c; bb = 0; }
        else if (h < 180) { rr = 0; gg = c; bb = x; }
        else if (h < 240) { rr = 0; gg = x; bb = c; }
        else if (h < 300) { rr = x; gg = 0; bb = c; }
        else { rr = c; gg = 0; bb = x; }

        r = (byte)Math.Round((rr + m) * 255);
        g = (byte)Math.Round((gg + m) * 255);
        b = (byte)Math.Round((bb + m) * 255);
    }

    private static void RgbToHsv(byte r, byte g, byte b, out double h, out double s, out double v)
    {
        double rd = r / 255.0;
        double gd = g / 255.0;
        double bd = b / 255.0;
        double max = Math.Max(rd, Math.Max(gd, bd));
        double min = Math.Min(rd, Math.Min(gd, bd));
        v = max;
        double d = max - min;
        s = max <= 0 ? 0 : d / max;
        if (d <= 0)
        {
            h = 0;
            return;
        }

        if (max == rd)
        {
            h = 60 * (((gd - bd) / d) % 6);
        }
        else if (max == gd)
        {
            h = 60 * ((bd - rd) / d + 2);
        }
        else
        {
            h = 60 * ((rd - gd) / d + 4);
        }

        if (h < 0)
        {
            h += 360;
        }
    }
}
