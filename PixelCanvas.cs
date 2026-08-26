using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using IconMaker.Core;

namespace IconMaker;

public sealed class PixelCanvas : FrameworkElement
{
    public const double GridThreshold = 8;

    private WriteableBitmap? _bitmap;
    private IconDocument? _document;
    private double _zoom = 8;
    private double _panX;
    private double _panY;
    private Point _lastPan;
    private bool _panning;
    private bool _pendingFit = true;

    public PixelCanvas()
    {
        Focusable = true;
        SnapsToDevicePixels = true;
        UseLayoutRounding = true;
        Cursor = Cursors.Cross;
        RenderOptions.SetBitmapScalingMode(this, BitmapScalingMode.NearestNeighbor);
        RenderOptions.SetEdgeMode(this, EdgeMode.Aliased);
        SizeChanged += (_, _) =>
        {
            if (_pendingFit)
            {
                Fit();
            }
        };
    }

    public event Action? ViewChanged;
    public event Action<int, int>? StrokeBegin;
    public event Action<int, int>? StrokeMove;
    public event Action? StrokeEnd;

    public bool PanMode { get; set; }

    public double Zoom => _zoom;

    public void Attach(IconDocument document)
    {
        _document = document;
        Reload();
        _pendingFit = true;
        if (ActualWidth > 1 && ActualHeight > 1)
        {
            Fit();
        }
    }

    public void Reload()
    {
        if (_document is null)
        {
            return;
        }

        bool sizeChanged = _bitmap is null
            || _bitmap.PixelWidth != _document.Width
            || _bitmap.PixelHeight != _document.Height;
        if (sizeChanged)
        {
            _bitmap = new WriteableBitmap(
                _document.Width,
                _document.Height,
                96,
                96,
                PixelFormats.Bgra32,
                null);
            RenderOptions.SetBitmapScalingMode(_bitmap, BitmapScalingMode.NearestNeighbor);
        }

        WriteableBitmap bitmap = _bitmap!;
        bitmap.WritePixels(
            new Int32Rect(0, 0, _document.Width, _document.Height),
            _document.Pixels,
            _document.Width * 4,
            0);

        if (sizeChanged && ActualWidth > 1 && ActualHeight > 1)
        {
            Fit();
            return;
        }

        InvalidateVisual();
    }

    public void Fit()
    {
        if (_document is null || ActualWidth < 2 || ActualHeight < 2)
        {
            return;
        }

        double zx = ActualWidth / _document.Width;
        double zy = ActualHeight / _document.Height;
        _zoom = Math.Max(0.05, Math.Min(zx, zy) * 0.92);
        _panX = (ActualWidth - _document.Width * _zoom) / 2;
        _panY = (ActualHeight - _document.Height * _zoom) / 2;
        _pendingFit = false;
        InvalidateVisual();
        ViewChanged?.Invoke();
    }

    public void ActualSize()
    {
        if (_document is null)
        {
            return;
        }

        _zoom = 1;
        _panX = (ActualWidth - _document.Width) / 2;
        _panY = (ActualHeight - _document.Height) / 2;
        _pendingFit = false;
        InvalidateVisual();
        ViewChanged?.Invoke();
    }

    protected override void OnRender(DrawingContext dc)
    {
        var view = new Rect(RenderSize);
        dc.DrawRectangle(Brushes.Transparent, null, view);
        if (_bitmap is null || _document is null)
        {
            return;
        }

        var dest = new Rect(_panX, _panY, _document.Width * _zoom, _document.Height * _zoom);
        Rect vis = Rect.Intersect(dest, view);
        if (vis.IsEmpty)
        {
            return;
        }

        dc.PushClip(new RectangleGeometry(view));
        DrawChecker(dc, dest, vis);
        var brush = new ImageBrush(_bitmap)
        {
            Viewbox = new Rect(
                (vis.X - dest.X) / dest.Width,
                (vis.Y - dest.Y) / dest.Height,
                vis.Width / dest.Width,
                vis.Height / dest.Height),
            ViewboxUnits = BrushMappingMode.RelativeToBoundingBox,
            Stretch = Stretch.Fill,
            AlignmentX = AlignmentX.Left,
            AlignmentY = AlignmentY.Top
        };
        RenderOptions.SetBitmapScalingMode(brush, BitmapScalingMode.NearestNeighbor);
        dc.DrawRectangle(brush, null, vis);
        if (_zoom >= GridThreshold)
        {
            DrawGrid(dc, dest, vis, _document.Width, _document.Height);
        }

        dc.Pop();
    }

    protected override void OnMouseDown(MouseButtonEventArgs e)
    {
        base.OnMouseDown(e);
        Focus();
        Point pos = e.GetPosition(this);
        if (PanMode || e.MiddleButton == MouseButtonState.Pressed)
        {
            _panning = true;
            _lastPan = pos;
            CaptureMouse();
            return;
        }

        if (e.LeftButton != MouseButtonState.Pressed)
        {
            return;
        }

        if (!HitPixel(pos, out int x, out int y))
        {
            return;
        }

        CaptureMouse();
        StrokeBegin?.Invoke(x, y);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        Point pos = e.GetPosition(this);
        if (_panning)
        {
            _panX += pos.X - _lastPan.X;
            _panY += pos.Y - _lastPan.Y;
            _lastPan = pos;
            InvalidateVisual();
            ViewChanged?.Invoke();
            return;
        }

        if (e.LeftButton != MouseButtonState.Pressed || !IsMouseCaptured)
        {
            return;
        }

        if (HitPixel(pos, out int x, out int y))
        {
            StrokeMove?.Invoke(x, y);
        }
    }

    protected override void OnMouseUp(MouseButtonEventArgs e)
    {
        base.OnMouseUp(e);
        _panning = false;
        ReleaseMouseCapture();
        StrokeEnd?.Invoke();
    }

    protected override void OnMouseWheel(MouseWheelEventArgs e)
    {
        base.OnMouseWheel(e);
        Point pos = e.GetPosition(this);
        double factor = e.Delta > 0 ? 1.25 : 0.8;
        double next = Math.Clamp(_zoom * factor, 0.05, 64);
        _panX = pos.X - (pos.X - _panX) * (next / _zoom);
        _panY = pos.Y - (pos.Y - _panY) * (next / _zoom);
        _zoom = next;
        _pendingFit = false;
        InvalidateVisual();
        ViewChanged?.Invoke();
        e.Handled = true;
    }

    protected override HitTestResult HitTestCore(PointHitTestParameters hitTestParameters)
        => new PointHitTestResult(this, hitTestParameters.HitPoint);

    private bool HitPixel(Point pos, out int x, out int y)
    {
        x = 0;
        y = 0;
        if (_document is null)
        {
            return false;
        }

        x = (int)Math.Floor((pos.X - _panX) / _zoom);
        y = (int)Math.Floor((pos.Y - _panY) / _zoom);
        return x >= 0 && y >= 0 && x < _document.Width && y < _document.Height;
    }

    private static readonly Brush CheckerTile = CreateChecker();

    private static Brush CreateChecker()
    {
        var light = new SolidColorBrush(Color.FromRgb(235, 235, 235));
        var dark = new SolidColorBrush(Color.FromRgb(200, 200, 200));
        light.Freeze();
        dark.Freeze();
        var group = new DrawingGroup();
        group.Children.Add(new GeometryDrawing(light, null, new RectangleGeometry(new Rect(0, 0, 16, 16))));
        group.Children.Add(new GeometryDrawing(dark, null, new RectangleGeometry(new Rect(8, 0, 8, 8))));
        group.Children.Add(new GeometryDrawing(dark, null, new RectangleGeometry(new Rect(0, 8, 8, 8))));
        var brush = new DrawingBrush(group)
        {
            TileMode = TileMode.Tile,
            Viewport = new Rect(0, 0, 16, 16),
            ViewportUnits = BrushMappingMode.Absolute,
            Stretch = Stretch.None
        };
        brush.Freeze();
        return brush;
    }

    private static void DrawChecker(DrawingContext dc, Rect dest, Rect vis)
    {
        dc.PushTransform(new TranslateTransform(dest.X, dest.Y));
        dc.DrawRectangle(CheckerTile, null, new Rect(vis.X - dest.X, vis.Y - dest.Y, vis.Width, vis.Height));
        dc.Pop();
    }

    private static void DrawGrid(DrawingContext dc, Rect dest, Rect vis, int width, int height)
    {
        var pen = new Pen(new SolidColorBrush(Color.FromArgb(70, 0, 0, 0)), 1);
        pen.Freeze();
        double cell = dest.Width / width;
        int x0 = Math.Clamp((int)Math.Floor((vis.Left - dest.X) / cell), 0, width);
        int x1 = Math.Clamp((int)Math.Ceiling((vis.Right - dest.X) / cell), 0, width);
        int y0 = Math.Clamp((int)Math.Floor((vis.Top - dest.Y) / cell), 0, height);
        int y1 = Math.Clamp((int)Math.Ceiling((vis.Bottom - dest.Y) / cell), 0, height);
        for (int i = x0; i <= x1; i++)
        {
            double x = dest.X + i * cell;
            dc.DrawLine(pen, new Point(x, vis.Top), new Point(x, vis.Bottom));
        }

        for (int i = y0; i <= y1; i++)
        {
            double y = dest.Y + i * cell;
            dc.DrawLine(pen, new Point(vis.Left, y), new Point(vis.Right, y));
        }
    }
}
