namespace IconMaker.Core;

public static class SquareFit
{
    public static (byte[] Pixels, int Size) Fit(byte[] source, int width, int height, int size)
    {
        byte[] square = new byte[size * size * 4];
        if (width < 1 || height < 1)
        {
            return (square, size);
        }

        int longSide = Math.Max(width, height);
        double scale = (double)size / longSide;
        int dw = Math.Max(1, (int)Math.Round(width * scale));
        int dh = Math.Max(1, (int)Math.Round(height * scale));
        dw = Math.Min(dw, size);
        dh = Math.Min(dh, size);
        int ox = (size - dw) / 2;
        int oy = (size - dh) / 2;

        for (int y = 0; y < dh; y++)
        {
            int sy = Math.Min(height - 1, (int)(y / scale));
            for (int x = 0; x < dw; x++)
            {
                int sx = Math.Min(width - 1, (int)(x / scale));
                int si = (sy * width + sx) * 4;
                int di = ((oy + y) * size + (ox + x)) * 4;
                square[di] = source[si];
                square[di + 1] = source[si + 1];
                square[di + 2] = source[si + 2];
                square[di + 3] = source[si + 3];
            }
        }

        return (square, size);
    }
}
