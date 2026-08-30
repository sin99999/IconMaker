using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using IconMaker.Core;

namespace IconMaker;

public enum PaintTool
{
    Pencil,
    Eraser,
    Eyedrop,
    Fill,
    Wand,
    RectSelect,
    Lasso
}

public sealed class MainViewModel : INotifyPropertyChanged
{
    public static readonly int[] SizePresets = [4, 16, 32, 48, 64, 128, 256, 512, 1024, 2048];

    private readonly LanguageStore _languages;
    private bool _busy;
    private bool _strokeOpen;
    private PaintTool _tool = PaintTool.Pencil;
    private int _brushSize = 1;
    private int _colorTolerance;
    private bool[]? _selection;
    private byte _r = 0;
    private byte _g = 0;
    private byte _b = 0;
    private SampleMode _sample = SampleMode.Nearest;
    private double _zoom = 1;
    private string? _pngPath;

    public MainViewModel(LanguageStore languages)
    {
        _languages = languages;
        Language = languages.Load();
        Text = UiStrings.For(Language);
        Document = new IconDocument(256, 256);
        UndoCommand = new RelayCommand(Undo, () => Document.CanUndo && !Busy);
        RedoCommand = new RelayCommand(Redo, () => Document.CanRedo && !Busy);
        RefreshPreviews();
        RefreshColor();
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    public event Action? DocumentChanged;
    public event Action? SelectionChanged;

    public IconDocument Document { get; private set; }
    public UiStrings Text { get; private set; }
    public UiLanguage Language { get; private set; }
    public RelayCommand UndoCommand { get; }
    public RelayCommand RedoCommand { get; }
    public WriteableBitmap? Preview16 { get; private set; }
    public WriteableBitmap? Preview32 { get; private set; }
    public WriteableBitmap? Preview48 { get; private set; }
    public WriteableBitmap? Preview48OnBlack { get; private set; }
    public WriteableBitmap? Preview48OnWhite { get; private set; }
    public WriteableBitmap? Preview256 { get; private set; }
    public SolidColorBrush ColorBrush { get; private set; } = new(Colors.Black);

    public PaintTool Tool
    {
        get => _tool;
        set
        {
            _tool = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(PencilOn));
            OnPropertyChanged(nameof(EraserOn));
            OnPropertyChanged(nameof(EyedropOn));
            OnPropertyChanged(nameof(FillOn));
            OnPropertyChanged(nameof(WandOn));
            OnPropertyChanged(nameof(RectSelectOn));
            OnPropertyChanged(nameof(LassoOn));
        }
    }

    public bool PencilOn => Tool == PaintTool.Pencil;
    public bool EraserOn => Tool == PaintTool.Eraser;
    public bool EyedropOn => Tool == PaintTool.Eyedrop;
    public bool FillOn => Tool == PaintTool.Fill;
    public bool WandOn => Tool == PaintTool.Wand;
    public bool RectSelectOn => Tool == PaintTool.RectSelect;
    public bool LassoOn => Tool == PaintTool.Lasso;

    public int BrushSize
    {
        get => _brushSize;
        set
        {
            _brushSize = Math.Clamp(value, 1, 16);
            OnPropertyChanged();
            OnPropertyChanged(nameof(BrushSizeLabel));
        }
    }

    public string BrushSizeLabel => $"{Text.BrushSize}: {BrushSize}";

    public int ColorTolerance
    {
        get => _colorTolerance;
        set
        {
            _colorTolerance = Math.Clamp(value, 0, 64);
            OnPropertyChanged();
            OnPropertyChanged(nameof(ColorToleranceLabel));
        }
    }

    public string ColorToleranceLabel => $"{Text.ColorTolerance}: {ColorTolerance}";

    public bool[]? Selection => _selection;
    public bool HasSelection => SelectionOps.HasAny(_selection);

    public byte R
    {
        get => _r;
        set { _r = value; RefreshColor(); OnPropertyChanged(); }
    }

    public byte G
    {
        get => _g;
        set { _g = value; RefreshColor(); OnPropertyChanged(); }
    }

    public byte B
    {
        get => _b;
        set { _b = value; RefreshColor(); OnPropertyChanged(); }
    }

    public SampleMode Sample
    {
        get => _sample;
        set
        {
            _sample = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(SampleLabel));
        }
    }

    public double Zoom
    {
        get => _zoom;
        set
        {
            _zoom = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(ZoomLabel));
        }
    }

    public bool Busy
    {
        get => _busy;
        private set
        {
            _busy = value;
            OnPropertyChanged();
            UndoCommand.RaiseCanExecuteChanged();
            RedoCommand.RaiseCanExecuteChanged();
        }
    }

    public bool Dirty => Document.Dirty;
    public string? PngPath => _pngPath;
    public string SizeLabel => $"{Document.Width} × {Document.Height}";
    public string ZoomLabel => $"{Math.Max(1, (int)Math.Round(Zoom * 100))}%";
    public string SampleLabel => Text.InterpolationPrefix + (Sample == SampleMode.Nearest ? Text.SampleNearest : Text.SampleSmooth);

    public void SetLanguage(UiLanguage language)
    {
        Language = language;
        _languages.Save(language);
        Text = UiStrings.For(language);
        OnPropertyChanged(nameof(Language));
        OnPropertyChanged(nameof(Text));
        OnPropertyChanged(nameof(SampleLabel));
        OnPropertyChanged(nameof(BrushSizeLabel));
        OnPropertyChanged(nameof(ColorToleranceLabel));
    }

    public void NewCanvas(int width, int height)
    {
        Document = new IconDocument(width, height);
        _pngPath = null;
        ClearSelection();
        RaiseDocument();
    }

    public void LoadPixels(byte[] pixels, int width, int height, string? pngPath, bool dirty)
    {
        var doc = new IconDocument(width, height);
        Buffer.BlockCopy(pixels, 0, doc.Pixels, 0, pixels.Length);
        doc.Dirty = dirty;
        Document = doc;
        _pngPath = pngPath;
        ClearSelection();
        RaiseDocument();
    }

    public void ClearSelection()
    {
        if (_selection is null)
        {
            return;
        }

        _selection = null;
        OnPropertyChanged(nameof(Selection));
        OnPropertyChanged(nameof(HasSelection));
        SelectionChanged?.Invoke();
    }

    public void ApplySelectionMask(bool[] mask)
    {
        _selection = mask;
        OnPropertyChanged(nameof(Selection));
        OnPropertyChanged(nameof(HasSelection));
        SelectionChanged?.Invoke();
    }

    public void BeginStroke(int x, int y)
    {
        if (Busy)
        {
            return;
        }

        if (Tool == PaintTool.Eyedrop)
        {
            Pick(x, y);
            return;
        }

        if (Tool == PaintTool.Wand)
        {
            _selection = SelectionOps.Wand(Document, x, y, ColorTolerance);
            OnPropertyChanged(nameof(Selection));
            OnPropertyChanged(nameof(HasSelection));
            SelectionChanged?.Invoke();
            return;
        }

        if (HasSelection && Tool == PaintTool.Fill)
        {
            Document.Snapshot();
            // 選択あり＋塗りつぶし: いまの色で塗る。透明にしたいときは消しゴム／Delete
            SelectionOps.FillMask(Document, _selection!, _b, _g, _r, 255);
            RaiseDocument();
            return;
        }

        if (HasSelection && Tool == PaintTool.Eraser)
        {
            Document.Snapshot();
            // 選択あり＋消しゴム: 選択範囲をすべて消す（透明）
            SelectionOps.ClearMask(Document, _selection!);
            RaiseDocument();
            return;
        }

        Document.Snapshot();
        if (Tool == PaintTool.Fill)
        {
            PaintOps.Flood(Document, x, y, _b, _g, _r, 255);
            RaiseDocument();
            return;
        }

        _strokeOpen = true;
        ApplyBrush(x, y);
        RaiseDocument();
    }

    public void MoveStroke(int x, int y)
    {
        if (!_strokeOpen || Busy)
        {
            return;
        }

        ApplyBrush(x, y);
        RaiseDocument();
    }

    public void EndStroke() => _strokeOpen = false;

    public void Undo()
    {
        if (Document.Undo())
        {
            RaiseDocument();
        }
    }

    public void Redo()
    {
        if (Document.Redo())
        {
            RaiseDocument();
        }
    }

    public async Task ResizeAsync(
        int width,
        int height,
        CanvasResizeMode mode = CanvasResizeMode.Stretch,
        int marginLeft = 0,
        int marginTop = 0,
        int marginRight = 0,
        int marginBottom = 0)
    {
        SampleMode sample = Sample;
        await TransformAsync(() => mode switch
        {
            CanvasResizeMode.PadCenter => CanvasPad.PadCenter(
                ClonePixels(), Document.Width, Document.Height, width, height),
            CanvasResizeMode.AddMargins => CanvasPad.AddMargins(
                ClonePixels(), Document.Width, Document.Height,
                marginLeft, marginTop, marginRight, marginBottom),
            _ => ImageTransform.Resize(
                ClonePixels(), Document.Width, Document.Height, width, height, sample)
        });
    }

    /// <summary>透明を削って内容だけの大きさにする。内容が無ければ false。</summary>
    public async Task<bool> TrimTransparentAsync()
    {
        if (Busy)
        {
            return false;
        }

        byte[] pixels = ClonePixels();
        int w = Document.Width;
        int h = Document.Height;
        Busy = true;
        try
        {
            (byte[] Pixels, int Width, int Height)? result =
                await Task.Run(() => ContentBounds.Trim(pixels, w, h));
            if (result is null)
            {
                return false;
            }

            Document.Snapshot();
            Document.Replace(result.Value.Pixels, result.Value.Width, result.Value.Height);
            ClearSelection();
            RaiseDocument();
            return true;
        }
        finally
        {
            Busy = false;
        }
    }

    /// <summary>内容を今のキャンバスいっぱいに拡大して中央へ。内容が無ければ false。</summary>
    public async Task<bool> FitContentToCanvasAsync()
    {
        if (Busy)
        {
            return false;
        }

        byte[] pixels = ClonePixels();
        int w = Document.Width;
        int h = Document.Height;
        SampleMode sample = Sample;
        Busy = true;
        try
        {
            (byte[] Pixels, int Width, int Height)? result = await Task.Run(() =>
                ContentBounds.FitToCanvas(pixels, w, h, w, h, sample));
            if (result is null)
            {
                return false;
            }

            Document.Snapshot();
            Document.Replace(result.Value.Pixels, result.Value.Width, result.Value.Height);
            ClearSelection();
            RaiseDocument();
            return true;
        }
        finally
        {
            Busy = false;
        }
    }

    public async Task Rotate45Async()
    {
        await TransformAsync(() => ImageTransform.Rotate45Clockwise(
            ClonePixels(), Document.Width, Document.Height));
    }

    public async Task Rotate90Async(bool clockwise)
    {
        await TransformAsync(() => ImageTransform.Rotate90(
            ClonePixels(), Document.Width, Document.Height, clockwise));
    }

    public async Task SavePngAsync(string path)
    {
        byte[] pixels = ClonePixels();
        int w = Document.Width;
        int h = Document.Height;
        Busy = true;
        try
        {
            await StaWork.Run(() => PngIo.SaveFile(path, pixels, w, h));
            _pngPath = path;
            Document.Dirty = false;
            OnPropertyChanged(nameof(Dirty));
        }
        finally
        {
            Busy = false;
        }
    }

    public async Task SaveIcoAsync(string path)
    {
        byte[] pixels = ClonePixels();
        int w = Document.Width;
        int h = Document.Height;
        Busy = true;
        try
        {
            await StaWork.Run(() => IcoWriter.SaveFile(path, pixels, w, h));
        }
        finally
        {
            Busy = false;
        }
    }

    public async Task SaveStorePackAsync(string folder)
    {
        byte[] pixels = ClonePixels();
        int w = Document.Width;
        int h = Document.Height;
        Busy = true;
        try
        {
            await StaWork.Run(() =>
            {
                StorePackWriter.WriteFolder(folder, pixels, w, h);
                IcoWriter.SaveFile(Path.Combine(folder, "icon.ico"), pixels, w, h);
            });
        }
        finally
        {
            Busy = false;
        }
    }

    public void Copy()
    {
        byte[] pixels = Document.Pixels;
        if (HasSelection)
        {
            pixels = (byte[])Document.Pixels.Clone();
            for (int i = 0; i < _selection!.Length; i++)
            {
                if (!_selection[i])
                {
                    int o = i * 4;
                    pixels[o] = 0;
                    pixels[o + 1] = 0;
                    pixels[o + 2] = 0;
                    pixels[o + 3] = 0;
                }
            }
        }

        BitmapSource bitmap = ToBitmap(pixels, Document.Width, Document.Height);
        var data = new DataObject();
        data.SetImage(bitmap);
        data.SetData("PNG", new MemoryStream(PngIo.Encode(pixels, Document.Width, Document.Height)));
        Clipboard.SetDataObject(data, true);
    }

    public void Cut()
    {
        Copy();
        Document.Snapshot();
        if (HasSelection)
        {
            SelectionOps.ClearMask(Document, _selection!);
        }
        else
        {
            Array.Clear(Document.Pixels);
        }

        Document.Dirty = true;
        RaiseDocument();
    }

    /// <summary>選択範囲を透過で塗りつぶす（塗りつぶしツール相当）。</summary>
    public void FillSelectionTransparent()
    {
        if (!HasSelection || Busy)
        {
            return;
        }

        Document.Snapshot();
        SelectionOps.ClearMask(Document, _selection!);
        RaiseDocument();
    }

    public bool TryPaste()
    {
        LoadedImage? loaded = ReadClipboard();
        if (loaded is null)
        {
            return false;
        }

        if (loaded.Width > IconDocument.MaxSide || loaded.Height > IconDocument.MaxSide)
        {
            return false;
        }

        Document.Snapshot();
        Document.Replace((byte[])loaded.Pixels.Clone(), loaded.Width, loaded.Height);
        RaiseDocument();
        return true;
    }

    public LoadedImage LoadFromPath(string path) => ImageLoader.Load(path);

    public async Task<LoadedImage> LoadPathAsync(string path)
    {
        Busy = true;
        try
        {
            return await StaWork.Run(() => ImageLoader.Load(path));
        }
        finally
        {
            Busy = false;
        }
    }

    public (byte[] File, IReadOnlyList<IcoFrame> Frames) ReadIco(string path)
    {
        byte[] file = File.ReadAllBytes(path);
        return (file, IcoReader.List(file));
    }

    private void ApplyBrush(int x, int y)
    {
        if (Tool == PaintTool.Eraser)
        {
            PaintOps.Brush(Document, x, y, BrushSize, 0, 0, 0, 0);
        }
        else
        {
            PaintOps.Brush(Document, x, y, BrushSize, _b, _g, _r, 255);
        }
    }

    private void Pick(int x, int y)
    {
        if (x < 0 || y < 0 || x >= Document.Width || y >= Document.Height)
        {
            return;
        }

        Document.Get(x, y, out byte b, out byte g, out byte r, out _);
        _b = b;
        _g = g;
        _r = r;
        OnPropertyChanged(nameof(R));
        OnPropertyChanged(nameof(G));
        OnPropertyChanged(nameof(B));
        RefreshColor();
    }

    private async Task TransformAsync(Func<(byte[] Pixels, int Width, int Height)> work)
    {
        Document.Snapshot();
        Busy = true;
        try
        {
            (byte[] pixels, int width, int height) = await Task.Run(work);
            Document.Replace(pixels, width, height);
            ClearSelection();
            RaiseDocument();
        }
        finally
        {
            Busy = false;
        }
    }

    private byte[] ClonePixels() => (byte[])Document.Pixels.Clone();

    private void RaiseDocument()
    {
        RefreshPreviews();
        OnPropertyChanged(nameof(SizeLabel));
        OnPropertyChanged(nameof(Dirty));
        UndoCommand.RaiseCanExecuteChanged();
        RedoCommand.RaiseCanExecuteChanged();
        DocumentChanged?.Invoke();
    }

    private void RefreshPreviews()
    {
        Preview16 = Preview(16);
        Preview32 = Preview(32);
        (byte[] square48, _) = SquareFit.Fit(Document.Pixels, Document.Width, Document.Height, 48);
        Preview48 = ToWriteable(square48, 48, 48);
        Preview48OnBlack = ToWriteable(
            PreviewComposite.OntoSolid(square48, 48, 48, 0, 0, 0), 48, 48);
        Preview48OnWhite = ToWriteable(
            PreviewComposite.OntoSolid(square48, 48, 48, 255, 255, 255), 48, 48);
        Preview256 = Preview(256);
        OnPropertyChanged(nameof(Preview16));
        OnPropertyChanged(nameof(Preview32));
        OnPropertyChanged(nameof(Preview48));
        OnPropertyChanged(nameof(Preview48OnBlack));
        OnPropertyChanged(nameof(Preview48OnWhite));
        OnPropertyChanged(nameof(Preview256));
    }

    private WriteableBitmap Preview(int size)
    {
        (byte[] square, _) = SquareFit.Fit(Document.Pixels, Document.Width, Document.Height, size);
        return ToWriteable(square, size, size);
    }

    private void RefreshColor()
    {
        ColorBrush = new SolidColorBrush(Color.FromRgb(_r, _g, _b));
        OnPropertyChanged(nameof(ColorBrush));
    }

    private static WriteableBitmap ToWriteable(byte[] pixels, int width, int height)
    {
        var bitmap = new WriteableBitmap(width, height, 96, 96, PixelFormats.Bgra32, null);
        bitmap.WritePixels(new Int32Rect(0, 0, width, height), pixels, width * 4, 0);
        RenderOptions.SetBitmapScalingMode(bitmap, BitmapScalingMode.NearestNeighbor);
        bitmap.Freeze();
        return bitmap;
    }

    private static BitmapSource ToBitmap(byte[] pixels, int width, int height)
        => ToWriteable(pixels, width, height);

    private static LoadedImage? ReadClipboard()
    {
        if (Clipboard.ContainsData("PNG") && Clipboard.GetData("PNG") is MemoryStream png)
        {
            png.Position = 0;
            return ImageLoader.Load(png, ".png");
        }

        if (!Clipboard.ContainsImage())
        {
            return null;
        }

        BitmapSource? source = Clipboard.GetImage();
        if (source is null)
        {
            return null;
        }
        var converted = new FormatConvertedBitmap(source, PixelFormats.Bgra32, null, 0);
        int w = converted.PixelWidth;
        int h = converted.PixelHeight;
        byte[] pixels = new byte[w * h * 4];
        converted.CopyPixels(pixels, w * 4, 0);
        return new LoadedImage(pixels, w, h, false);
    }

    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
