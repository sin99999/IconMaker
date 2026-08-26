namespace IconMaker.Core;

public static class AppMark
{
    public static byte[] Pixels256()
    {
        const int size = 256;
        byte[] px = new byte[size * size * 4];
        FillRect(px, size, 24, 24, 208, 208, 32, 64, 110, 255);
        FillRect(px, size, 40, 40, 176, 176, 240, 201, 35, 255);
        FillRect(px, size, 48, 48, 160, 160, 32, 64, 110, 255);
        DrawCell(px, size, 64, 64, 16, 16, 200, 200, 200, 255);
        DrawCell(px, size, 88, 64, 32, 32, 200, 200, 200, 255);
        DrawCell(px, size, 128, 64, 48, 48, 200, 200, 200, 255);
        FillRect(px, size, 72, 140, 36, 36, 232, 185, 35, 255);
        FillRect(px, size, 120, 140, 36, 36, 220, 40, 40, 255);
        FillRect(px, size, 168, 140, 36, 36, 255, 255, 255, 255);
        return px;
    }

    public static void WriteIco(string path)
        => IcoWriter.SaveFile(path, Pixels256(), 256, 256);

    private static void DrawCell(byte[] px, int size, int x, int y, int w, int h, byte b, byte g, byte r, byte a)
    {
        FillRect(px, size, x, y, w, h, 80, 90, 100, 255);
        FillRect(px, size, x + 2, y + 2, w - 4, h - 4, b, g, r, a);
    }

    private static void FillRect(byte[] px, int size, int x, int y, int w, int h, byte b, byte g, byte r, byte a)
    {
        int x1 = Math.Max(0, x);
        int y1 = Math.Max(0, y);
        int x2 = Math.Min(size, x + w);
        int y2 = Math.Min(size, y + h);
        for (int py = y1; py < y2; py++)
        {
            for (int px0 = x1; px0 < x2; px0++)
            {
                int i = (py * size + px0) * 4;
                px[i] = b;
                px[i + 1] = g;
                px[i + 2] = r;
                px[i + 3] = a;
            }
        }
    }
}
