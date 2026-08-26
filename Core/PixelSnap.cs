namespace IconMaker.Core;

internal readonly struct PixelSnap
{
    public PixelSnap(int width, int height, byte[] pixels)
    {
        Width = width;
        Height = height;
        Pixels = pixels;
    }

    public int Width { get; }
    public int Height { get; }
    public byte[] Pixels { get; }
}
