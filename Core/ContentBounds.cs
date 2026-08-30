namespace IconMaker.Core;

/// <summary>不透明（色の乗った）画素の外接矩形。</summary>
public static class ContentBounds
{
    /// <summary>アルファが threshold 超の画素を内容とみなす。見つからなければ false。</summary>
    public static bool TryGet(
        byte[] pixels,
        int width,
        int height,
        out int x0,
        out int y0,
        out int x1,
        out int y1,
        byte alphaThreshold = 0)
    {
        x0 = width;
        y0 = height;
        x1 = -1;
        y1 = -1;
        if (width < 1 || height < 1 || pixels.Length < width * height * 4)
        {
            return false;
        }

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                byte a = pixels[(y * width + x) * 4 + 3];
                if (a <= alphaThreshold)
                {
                    continue;
                }

                if (x < x0)
                {
                    x0 = x;
                }

                if (y < y0)
                {
                    y0 = y;
                }

                if (x > x1)
                {
                    x1 = x;
                }

                if (y > y1)
                {
                    y1 = y;
                }
            }
        }

        return x1 >= x0 && y1 >= y0;
    }

    public static (byte[] Pixels, int Width, int Height)? Trim(
        byte[] pixels,
        int width,
        int height,
        byte alphaThreshold = 0)
    {
        if (!TryGet(pixels, width, height, out int x0, out int y0, out int x1, out int y1, alphaThreshold))
        {
            return null;
        }

        int nw = x1 - x0 + 1;
        int nh = y1 - y0 + 1;
        byte[] dest = new byte[nw * nh * 4];
        for (int y = 0; y < nh; y++)
        {
            int src = ((y0 + y) * width + x0) * 4;
            int dst = y * nw * 4;
            Buffer.BlockCopy(pixels, src, dest, dst, nw * 4);
        }

        return (dest, nw, nh);
    }

    /// <summary>
    /// 内容だけ切り出して、アスペクトを保ったままキャンバスへ拡大／縮小して中央配置する。
    /// 余白は透過。
    /// </summary>
    public static (byte[] Pixels, int Width, int Height)? FitToCanvas(
        byte[] pixels,
        int width,
        int height,
        int canvasWidth,
        int canvasHeight,
        SampleMode mode,
        byte alphaThreshold = 0)
    {
        if (canvasWidth < 1 || canvasHeight < 1)
        {
            return null;
        }

        var trimmed = Trim(pixels, width, height, alphaThreshold);
        if (trimmed is null)
        {
            return null;
        }

        (byte[] crop, int cw, int ch) = trimmed.Value;
        double scale = Math.Min((double)canvasWidth / cw, (double)canvasHeight / ch);
        int dw = Math.Max(1, (int)Math.Round(cw * scale));
        int dh = Math.Max(1, (int)Math.Round(ch * scale));
        dw = Math.Min(dw, canvasWidth);
        dh = Math.Min(dh, canvasHeight);
        (byte[] scaled, _, _) = ImageTransform.Resize(crop, cw, ch, dw, dh, mode);
        byte[] dest = new byte[canvasWidth * canvasHeight * 4];
        int ox = (canvasWidth - dw) / 2;
        int oy = (canvasHeight - dh) / 2;
        for (int y = 0; y < dh; y++)
        {
            Buffer.BlockCopy(
                scaled,
                y * dw * 4,
                dest,
                ((oy + y) * canvasWidth + ox) * 4,
                dw * 4);
        }

        return (dest, canvasWidth, canvasHeight);
    }
}
