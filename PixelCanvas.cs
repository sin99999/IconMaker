using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using IconMaker.Core;

namespace IconMaker;

public enum CanvasMarquee
{
    Off,
    Rect,
    Lasso
}

public sealed class PixelCanvas : FrameworkElement
{
    public const double GridThreshold = 8;
    public const double BrushCursorMinScreen = 6;

    private WriteableBitmap? _bitmap;
    private IconDocument? _document;
    private bool[]? _selection;
    private double _zoom = 8;
    private double _panX;
    private double _panY;
    private Point _lastPan;
    private Point _pointer = new(-1, -1);
    private bool _panning;
    private bool _pendingFit = true;
    private int _brushSize = 1;
    private bool _showBrushCursor;
    private CanvasMarquee _marquee;
    private bool _marqueeOpen;
    private int _rectX0;
    private int _rectY0;
    private int _rectX1;
    private int _rectY1;
    private readonly List<(int X, int Y)> _lasso = [];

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
    public event Action<bool[]>? MarqueeCompleted;

    public bool PanMode { get; set; }

    public CanvasMarquee Marquee
    {
        get => _marquee;
        set
        {
            _marquee = value;
            if (value == CanvasMarquee.Off)
            {
                CancelMarquee();
            }

            RefreshCursor();
        }
    }

    public double Zoom => _zoom;

    public int BrushSize
    {
        get => _brushSize;
        set
        {
            _brushSize = Math.Clamp(value, 1, 16);
            InvalidateVisual();
            RefreshCursor();
        }
    }

    public bool ShowBrushCursor
    {
        get => _showBrushCursor;
        set
        {
            _showBrushCursor = value;
            InvalidateVisual();
            RefreshCursor();
        }
    }

    public void Attach(IconDocument document)
    {
        _document = document;
        _selection = null;
        Reload();
        _pendingFit = true;
        if (ActualWidth > 1 && ActualHeight > 1)
        {
            Fit();
        }
    }

    public void SetSelection(bool[]? mask)
    {
        _selection = mask;
        InvalidateVisual();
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
        RefreshCursor();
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
        RefreshCursor();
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

        DrawSelection(dc, dest);
        DrawMarqueeDraft(dc, dest);
        DrawBrushCursor(dc);
        dc.Pop();
    }

    protected override void OnMouseDown(MouseButtonEventArgs e)
    {
        base.OnMouseDown(e);
        Focus();
        Point pos = e.GetPosition(this);
        _pointer = pos;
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
        if (_marquee != CanvasMarquee.Off)
        {
            BeginMarquee(x, y);
            return;
        }

        StrokeBegin?.Invoke(x, y);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        Point pos = e.GetPosition(this);
        _pointer = pos;
        if (_panning)
        {
            _panX += pos.X - _lastPan.X;
            _panY += pos.Y - _lastPan.Y;
            _lastPan = pos;
            InvalidateVisual();
            ViewChanged?.Invoke();
            return;
        }

        if (_showBrushCursor || _marqueeOpen)
        {
            InvalidateVisual();
            RefreshCursor();
        }

        if (e.LeftButton != MouseButtonState.Pressed || !IsMouseCaptured)
        {
            return;
        }

        if (!HitPixel(pos, out int x, out int y))
        {
            return;
        }

        if (_marqueeOpen)
        {
            MoveMarquee(x, y);
            return;
        }

        StrokeMove?.Invoke(x, y);
    }

    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);
        _pointer = new Point(-1, -1);
        InvalidateVisual();
    }

    protected override void OnMouseUp(MouseButtonEventArgs e)
    {
        base.OnMouseUp(e);
        _panning = false;
        if (_marqueeOpen)
        {
            EndMarquee();
            ReleaseMouseCapture();
            return;
        }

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
        RefreshCursor();
        e.Handled = true;
    }

    protected override HitTestResult HitTestCore(PointHitTestParameters hitTestParameters)
        => new PointHitTestResult(this, hitTestParameters.HitPoint);

    private void RefreshCursor()
    {
        if (PanMode)
        {
            Cursor = Cursors.Hand;
            return;
        }

        if (_showBrushCursor && BrushScreenDiameter() >= BrushCursorMinScreen)
        {
            Cursor = Cursors.None;
            return;
        }

        Cursor = Cursors.Cross;
    }

    private void BeginMarquee(int x, int y)
    {
        _marqueeOpen = true;
        _rectX0 = _rectX1 = x;
        _rectY0 = _rectY1 = y;
        _lasso.Clear();
        _lasso.Add((x, y));
        InvalidateVisual();
    }

    private void MoveMarquee(int x, int y)
    {
        if (_marquee == CanvasMarquee.Rect)
        {
            _rectX1 = x;
            _rectY1 = y;
        }
        else if (_marquee == CanvasMarquee.Lasso)
        {
            (int lx, int ly) = _lasso[^1];
            if (lx != x || ly != y)
            {
                _lasso.Add((x, y));
            }
        }

        InvalidateVisual();
    }

    private void EndMarquee()
    {
        if (!_marqueeOpen || _document is null)
        {
            CancelMarquee();
            return;
        }

        bool[] mask = _marquee switch
        {
            CanvasMarquee.Rect => SelectionOps.FromRect(
                _document.Width, _document.Height, _rectX0, _rectY0, _rectX1, _rectY1),
            CanvasMarquee.Lasso => SelectionOps.FromLasso(
                _document.Width, _document.Height, _lasso),
            _ => new bool[_document.Width * _document.Height]
        };
        CancelMarquee();
        MarqueeCompleted?.Invoke(mask);
    }

    private void CancelMarquee()
    {
        _marqueeOpen = false;
        _lasso.Clear();
        InvalidateVisual();
    }

    private void DrawMarqueeDraft(DrawingContext dc, Rect dest)
    {
        if (!_marqueeOpen || _document is null)
        {
            return;
        }

        if (_marquee == CanvasMarquee.Rect)
        {
            int left = Math.Min(_rectX0, _rectX1);
            int top = Math.Min(_rectY0, _rectY1);
            int right = Math.Max(_rectX0, _rectX1) + 1;
            int bottom = Math.Max(_rectY0, _rectY1) + 1;
            var screen = new Rect(
                dest.X + left * _zoom,
                dest.Y + top * _zoom,
                (right - left) * _zoom,
                (bottom - top) * _zoom);
            dc.DrawRectangle(null, BrushCursorOuterBlack, screen);
            dc.DrawRectangle(null, BrushCursorWhite, screen);
            return;
        }

        if (_marquee == CanvasMarquee.Lasso && _lasso.Count >= 1)
        {
            var geo = new StreamGeometry();
            using (StreamGeometryContext ctx = geo.Open())
            {
                Point first = PixelToScreen(dest, _lasso[0].X, _lasso[0].Y);
                ctx.BeginFigure(first, false, false);
                for (int i = 1; i < _lasso.Count; i++)
                {
                    ctx.LineTo(PixelToScreen(dest, _lasso[i].X, _lasso[i].Y), true, false);
                }

                ctx.LineTo(first, true, false);
            }

            geo.Freeze();
            dc.DrawGeometry(null, BrushCursorOuterBlack, geo);
            dc.DrawGeometry(null, BrushCursorWhite, geo);
        }
    }

    private Point PixelToScreen(Rect dest, int x, int y)
        => new(dest.X + (x + 0.5) * _zoom, dest.Y + (y + 0.5) * _zoom);

    private double BrushScreenDiameter() => _brushSize * _zoom;

    private void DrawBrushCursor(DrawingContext dc)
    {
        if (!_showBrushCursor || _pointer.X < 0 || _document is null)
        {
            return;
        }

        if (!HitPixel(_pointer, out int px, out int py))
        {
            return;
        }

        double diameter = BrushScreenDiameter();
        if (diameter < BrushCursorMinScreen)
        {
            return;
        }

        // PaintOps.Brush と同じ正方形範囲の中心に、黒白黒の二重（三重）リング
        int half = Math.Max(1, _brushSize) / 2;
        int start = _brushSize % 2 == 0 ? 1 - half : -half;
        double left = _panX + (px + start) * _zoom;
        double top = _panY + (py + start) * _zoom;
        double size = _brushSize * _zoom;
        var center = new Point(left + size / 2, top + size / 2);
        double r = size / 2;
        // 明暗どちらの下地でも輪郭が残るように、外黒 → 白 → 内黒
        dc.DrawEllipse(null, BrushCursorOuterBlack, center, r + 1.5, r + 1.5);
        dc.DrawEllipse(null, BrushCursorWhite, center, r, r);
        if (r > 2)
        {
            dc.DrawEllipse(null, BrushCursorInnerBlack, center, Math.Max(0.5, r - 1.5), Math.Max(0.5, r - 1.5));
        }
    }

    private void DrawSelection(DrawingContext dc, Rect dest)
    {
        if (_selection is null || _document is null || !SelectionOps.HasAny(_selection))
        {
            return;
        }

        int w = _document.Width;
        int h = _document.Height;
        if (_selection.Length != w * h)
        {
            return;
        }

        byte[] overlay = new byte[w * h * 4];
        for (int i = 0; i < _selection.Length; i++)
        {
            if (!_selection[i])
            {
                continue;
            }

            int o = i * 4;
            overlay[o] = 255;
            overlay[o + 1] = 180;
            overlay[o + 2] = 40;
            overlay[o + 3] = 90;
        }

        var bmp = new WriteableBitmap(w, h, 96, 96, PixelFormats.Bgra32, null);
        bmp.WritePixels(new Int32Rect(0, 0, w, h), overlay, w * 4, 0);
        RenderOptions.SetBitmapScalingMode(bmp, BitmapScalingMode.NearestNeighbor);
        dc.DrawImage(bmp, dest);
    }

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
    private static readonly Pen BrushCursorOuterBlack = CreateFrozenPen(Color.FromArgb(230, 0, 0, 0), 1.5);
    private static readonly Pen BrushCursorWhite = CreateFrozenPen(Color.FromArgb(240, 255, 255, 255), 1.5);
    private static readonly Pen BrushCursorInnerBlack = CreateFrozenPen(Color.FromArgb(230, 0, 0, 0), 1);

    private static Pen CreateFrozenPen(Color color, double thickness)
    {
        var pen = new Pen(new SolidColorBrush(color), thickness);
        pen.Freeze();
        return pen;
    }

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
