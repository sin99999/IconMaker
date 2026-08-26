namespace IconMaker.Core;

public enum SampleMode
{
    Nearest,
    Smooth
}

public static class ImageTransform
{
    public static (byte[] Pixels, int Width, int Height) Resize(
        byte[] source,
        int width,
        int height,
        int newWidth,
        int newHeight,
        SampleMode mode)
    {
        if (mode == SampleMode.Nearest
            && width > 0
            && height > 0
            && newWidth % width == 0
            && newHeight % height == 0)
        {
            return ScaleInteger(source, width, height, newWidth / width, newHeight / height);
        }

        byte[] dest = new byte[newWidth * newHeight * 4];
        for (int y = 0; y < newHeight; y++)
        {
            for (int x = 0; x < newWidth; x++)
            {
                if (mode == SampleMode.Nearest)
                {
                    int sx = Math.Min(width - 1, (int)((x + 0.5) * width / newWidth));
                    int sy = Math.Min(height - 1, (int)((y + 0.5) * height / newHeight));
                    int si = (sy * width + sx) * 4;
                    int di = (y * newWidth + x) * 4;
                    dest[di] = source[si];
                    dest[di + 1] = source[si + 1];
                    dest[di + 2] = source[si + 2];
                    dest[di + 3] = source[si + 3];
                }
                else
                {
                    double sx = (x + 0.5) * width / newWidth - 0.5;
                    double sy = (y + 0.5) * height / newHeight - 0.5;
                    SampleBicubic(source, width, height, sx, sy, dest, (y * newWidth + x) * 4);
                }
            }
        }

        return (dest, newWidth, newHeight);
    }

    public static (byte[] Pixels, int Width, int Height) Rotate90(byte[] source, int width, int height, bool clockwise)
    {
        int nw = height;
        int nh = width;
        byte[] dest = new byte[nw * nh * 4];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int nx = clockwise ? height - 1 - y : y;
                int ny = clockwise ? x : width - 1 - x;
                int si = (y * width + x) * 4;
                int di = (ny * nw + nx) * 4;
                dest[di] = source[si];
                dest[di + 1] = source[si + 1];
                dest[di + 2] = source[si + 2];
                dest[di + 3] = source[si + 3];
            }
        }

        return (dest, nw, nh);
    }

    public static (byte[] Pixels, int Width, int Height) Rotate45Clockwise(
        byte[] source,
        int width,
        int height)
    {
        const double rad = Math.PI / 4;
        double cos = Math.Cos(rad);
        double sin = Math.Sin(rad);
        int nw = (int)Math.Ceiling(Math.Abs(width * cos) + Math.Abs(height * sin));
        int nh = (int)Math.Ceiling(Math.Abs(width * sin) + Math.Abs(height * cos));
        nw = Math.Max(1, Math.Min(IconDocument.MaxSide, nw));
        nh = Math.Max(1, Math.Min(IconDocument.MaxSide, nh));
        byte[] dest = new byte[nw * nh * 4];
        double cx = (width - 1) / 2.0;
        double cy = (height - 1) / 2.0;
        double ncx = (nw - 1) / 2.0;
        double ncy = (nh - 1) / 2.0;

        for (int y = 0; y < nh; y++)
        {
            for (int x = 0; x < nw; x++)
            {
                double dx = x - ncx;
                double dy = y - ncy;
                double sx = dx * cos + dy * sin + cx;
                double sy = -dx * sin + dy * cos + cy;
                SampleBilinearPremul(source, width, height, sx, sy, dest, (y * nw + x) * 4);
            }
        }

        return (dest, nw, nh);
    }

    private static (byte[] Pixels, int Width, int Height) ScaleInteger(
        byte[] source,
        int width,
        int height,
        int scaleX,
        int scaleY)
    {
        int nw = width * scaleX;
        int nh = height * scaleY;
        byte[] dest = new byte[nw * nh * 4];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int si = (y * width + x) * 4;
                for (int dy = 0; dy < scaleY; dy++)
                {
                    int row = (y * scaleY + dy) * nw;
                    for (int dx = 0; dx < scaleX; dx++)
                    {
                        int di = (row + x * scaleX + dx) * 4;
                        dest[di] = source[si];
                        dest[di + 1] = source[si + 1];
                        dest[di + 2] = source[si + 2];
                        dest[di + 3] = source[si + 3];
                    }
                }
            }
        }

        return (dest, nw, nh);
    }

    private static void SampleBilinearPremul(
        byte[] source,
        int width,
        int height,
        double sx,
        double sy,
        byte[] dest,
        int di)
    {
        if (sx < -1 || sy < -1 || sx > width || sy > height)
        {
            return;
        }

        int x0 = (int)Math.Floor(sx);
        int y0 = (int)Math.Floor(sy);
        double fx = sx - x0;
        double fy = sy - y0;
        Premul(source, width, height, x0, y0, out double b00, out double g00, out double r00, out double a00);
        Premul(source, width, height, x0 + 1, y0, out double b10, out double g10, out double r10, out double a10);
        Premul(source, width, height, x0, y0 + 1, out double b01, out double g01, out double r01, out double a01);
        Premul(source, width, height, x0 + 1, y0 + 1, out double b11, out double g11, out double r11, out double a11);
        double w00 = (1 - fx) * (1 - fy);
        double w10 = fx * (1 - fy);
        double w01 = (1 - fx) * fy;
        double w11 = fx * fy;
        double a = a00 * w00 + a10 * w10 + a01 * w01 + a11 * w11;
        if (a <= 0)
        {
            return;
        }

        dest[di] = (byte)Math.Clamp((int)Math.Round((b00 * w00 + b10 * w10 + b01 * w01 + b11 * w11) / a), 0, 255);
        dest[di + 1] = (byte)Math.Clamp((int)Math.Round((g00 * w00 + g10 * w10 + g01 * w01 + g11 * w11) / a), 0, 255);
        dest[di + 2] = (byte)Math.Clamp((int)Math.Round((r00 * w00 + r10 * w10 + r01 * w01 + r11 * w11) / a), 0, 255);
        dest[di + 3] = (byte)Math.Clamp((int)Math.Round(a * 255), 0, 255);
    }

    private static void Premul(
        byte[] source,
        int width,
        int height,
        int x,
        int y,
        out double b,
        out double g,
        out double r,
        out double a)
    {
        if (x < 0 || y < 0 || x >= width || y >= height)
        {
            b = 0;
            g = 0;
            r = 0;
            a = 0;
            return;
        }

        int i = (y * width + x) * 4;
        a = source[i + 3] / 255.0;
        b = source[i] * a;
        g = source[i + 1] * a;
        r = source[i + 2] * a;
    }

    private static void SampleBicubic(byte[] source, int width, int height, double sx, double sy, byte[] dest, int di)
    {
        int x0 = (int)Math.Floor(sx);
        int y0 = (int)Math.Floor(sy);
        double fx = sx - x0;
        double fy = sy - y0;
        for (int c = 0; c < 4; c++)
        {
            double col = 0;
            for (int m = -1; m <= 2; m++)
            {
                double row = 0;
                for (int n = -1; n <= 2; n++)
                {
                    row += Cubic(fx - n) * Channel(source, width, height, x0 + n, y0 + m, c);
                }

                col += Cubic(fy - m) * row;
            }

            dest[di + c] = (byte)Math.Clamp((int)Math.Round(col), 0, 255);
        }
    }

    private static double Cubic(double t)
    {
        t = Math.Abs(t);
        if (t <= 1)
        {
            return 1.5 * t * t * t - 2.5 * t * t + 1;
        }

        if (t < 2)
        {
            return -0.5 * t * t * t + 2.5 * t * t - 4 * t + 2;
        }

        return 0;
    }

    private static double Channel(byte[] source, int width, int height, int x, int y, int c)
    {
        if (x < 0 || y < 0 || x >= width || y >= height)
        {
            return 0;
        }

        return source[(y * width + x) * 4 + c];
    }
}
