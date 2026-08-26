namespace IconMaker.Core;

public sealed class IconDocument
{
    public const int UndoLimit = 20;
    public const int MaxSide = 4096;

    private readonly List<PixelSnap> _undo = [];
    private readonly List<PixelSnap> _redo = [];

    public IconDocument(int width, int height)
    {
        if (width < 1 || height < 1 || width > MaxSide || height > MaxSide)
        {
            throw new ArgumentOutOfRangeException(nameof(width));
        }

        Width = width;
        Height = height;
        Pixels = new byte[width * height * 4];
    }

    public int Width { get; private set; }
    public int Height { get; private set; }
    public byte[] Pixels { get; private set; }
    public bool Dirty { get; set; }
    public bool CanUndo => _undo.Count > 0;
    public bool CanRedo => _redo.Count > 0;

    public IconDocument Clone()
    {
        var copy = new IconDocument(Width, Height);
        Buffer.BlockCopy(Pixels, 0, copy.Pixels, 0, Pixels.Length);
        copy.Dirty = Dirty;
        return copy;
    }

    public void Replace(byte[] pixels, int width, int height)
    {
        Width = width;
        Height = height;
        Pixels = pixels;
        Dirty = true;
    }

    public void Snapshot()
    {
        _undo.Add(new PixelSnap(Width, Height, (byte[])Pixels.Clone()));
        if (_undo.Count > UndoLimit)
        {
            _undo.RemoveAt(0);
        }

        _redo.Clear();
    }

    public bool Undo()
    {
        if (_undo.Count == 0)
        {
            return false;
        }

        _redo.Add(new PixelSnap(Width, Height, (byte[])Pixels.Clone()));
        Apply(_undo[^1]);
        _undo.RemoveAt(_undo.Count - 1);
        Dirty = true;
        return true;
    }

    public bool Redo()
    {
        if (_redo.Count == 0)
        {
            return false;
        }

        _undo.Add(new PixelSnap(Width, Height, (byte[])Pixels.Clone()));
        Apply(_redo[^1]);
        _redo.RemoveAt(_redo.Count - 1);
        Dirty = true;
        return true;
    }

    public int Offset(int x, int y) => (y * Width + x) * 4;

    public void Get(int x, int y, out byte b, out byte g, out byte r, out byte a)
    {
        int i = Offset(x, y);
        b = Pixels[i];
        g = Pixels[i + 1];
        r = Pixels[i + 2];
        a = Pixels[i + 3];
    }

    public void Set(int x, int y, byte b, byte g, byte r, byte a)
    {
        int i = Offset(x, y);
        Pixels[i] = b;
        Pixels[i + 1] = g;
        Pixels[i + 2] = r;
        Pixels[i + 3] = a;
    }

    private void Apply(PixelSnap snap)
    {
        Width = snap.Width;
        Height = snap.Height;
        Pixels = snap.Pixels;
    }
}
