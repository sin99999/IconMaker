namespace IconMaker.Core;

public enum CanvasResizeMode
{
    /// <summary>現行どおり引き伸ばし。</summary>
    Stretch,
    /// <summary>大きさだけ変えて中央に置く（引き伸ばさない。はみ出しは切る）。</summary>
    PadCenter,
    /// <summary>上下左右に透明を足す。</summary>
    AddMargins
}

/// <summary>キャンバスを広げて余白を足す（画素は引き伸ばさない）。</summary>
public static class CanvasPad
{
    public static (byte[] Pixels, int Width, int Height) PadCenter(
        byte[] source,
        int width,
        int height,
        int newWidth,
        int newHeight)
    {
        byte[] dest = new byte[newWidth * newHeight * 4];
        int ox = (newWidth - width) / 2;
        int oy = (newHeight - height) / 2;
        CopyInto(source, width, height, dest, newWidth, newHeight, ox, oy);
        return (dest, newWidth, newHeight);
    }

    public static (byte[] Pixels, int Width, int Height) AddMargins(
        byte[] source,
        int width,
        int height,
        int left,
        int top,
        int right,
        int bottom)
    {
        left = Math.Max(0, left);
        top = Math.Max(0, top);
        right = Math.Max(0, right);
        bottom = Math.Max(0, bottom);
        int nw = width + left + right;
        int nh = height + top + bottom;
        if (nw > IconDocument.MaxSide || nh > IconDocument.MaxSide)
        {
            throw new ArgumentOutOfRangeException(nameof(left));
        }

        byte[] dest = new byte[nw * nh * 4];
        CopyInto(source, width, height, dest, nw, nh, left, top);
        return (dest, nw, nh);
    }

    private static void CopyInto(
        byte[] source,
        int width,
        int height,
        byte[] dest,
        int destWidth,
        int destHeight,
        int ox,
        int oy)
    {
        for (int y = 0; y < height; y++)
        {
            int dy = y + oy;
            if (dy < 0 || dy >= destHeight)
            {
                continue;
            }

            for (int x = 0; x < width; x++)
            {
                int dx = x + ox;
                if (dx < 0 || dx >= destWidth)
                {
                    continue;
                }

                int si = (y * width + x) * 4;
                int di = (dy * destWidth + dx) * 4;
                dest[di] = source[si];
                dest[di + 1] = source[si + 1];
                dest[di + 2] = source[si + 2];
                dest[di + 3] = source[si + 3];
            }
        }
    }
}
