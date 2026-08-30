namespace IconMaker.Core;

/// <summary>色・矩形・投げ縄の選択と、選択マスクへの塗り／消去。</summary>
public static class SelectionOps
{
    public static bool[] FromRect(int width, int height, int x0, int y0, int x1, int y1)
    {
        var mask = new bool[width * height];
        int left = Math.Clamp(Math.Min(x0, x1), 0, width - 1);
        int right = Math.Clamp(Math.Max(x0, x1), 0, width - 1);
        int top = Math.Clamp(Math.Min(y0, y1), 0, height - 1);
        int bottom = Math.Clamp(Math.Max(y0, y1), 0, height - 1);
        if (width < 1 || height < 1)
        {
            return mask;
        }

        for (int y = top; y <= bottom; y++)
        {
            int row = y * width;
            for (int x = left; x <= right; x++)
            {
                mask[row + x] = true;
            }
        }

        return mask;
    }

    public static bool[] FromLasso(int width, int height, IReadOnlyList<(int X, int Y)> points)
    {
        var mask = new bool[width * height];
        if (width < 1 || height < 1 || points.Count < 3)
        {
            return mask;
        }

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (PointInPolygon(x + 0.5, y + 0.5, points))
                {
                    mask[y * width + x] = true;
                }
            }
        }

        return mask;
    }

    /// <summary>偶数奇偶ルールの点内判定。</summary>
    public static bool PointInPolygon(double px, double py, IReadOnlyList<(int X, int Y)> points)
    {
        bool inside = false;
        int n = points.Count;
        for (int i = 0, j = n - 1; i < n; j = i++)
        {
            double xi = points[i].X;
            double yi = points[i].Y;
            double xj = points[j].X;
            double yj = points[j].Y;
            bool intersect = ((yi > py) != (yj > py))
                && (px < (xj - xi) * (py - yi) / (yj - yi + double.Epsilon) + xi);
            if (intersect)
            {
                inside = !inside;
            }
        }

        return inside;
    }

    public static bool[] Wand(
        IconDocument doc,
        int sx,
        int sy,
        int tolerance)
    {
        int w = doc.Width;
        int h = doc.Height;
        var mask = new bool[w * h];
        if (sx < 0 || sy < 0 || sx >= w || sy >= h)
        {
            return mask;
        }

        int tol = Math.Clamp(tolerance, 0, 255);
        doc.Get(sx, sy, out byte tb, out byte tg, out byte tr, out byte ta);
        var stack = new Stack<(int X, int Y)>();
        stack.Push((sx, sy));

        while (stack.Count > 0)
        {
            (int x, int y) = stack.Pop();
            if (x < 0 || y < 0 || x >= w || y >= h)
            {
                continue;
            }

            int idx = y * w + x;
            if (mask[idx])
            {
                continue;
            }

            doc.Get(x, y, out byte pb, out byte pg, out byte pr, out byte pa);
            if (!WithinTolerance(pb, pg, pr, pa, tb, tg, tr, ta, tol))
            {
                continue;
            }

            mask[idx] = true;
            stack.Push((x + 1, y));
            stack.Push((x - 1, y));
            stack.Push((x, y + 1));
            stack.Push((x, y - 1));
        }

        return mask;
    }

    public static void FillMask(
        IconDocument doc,
        bool[] mask,
        byte b,
        byte g,
        byte r,
        byte a)
    {
        if (mask.Length != doc.Width * doc.Height)
        {
            return;
        }

        for (int i = 0; i < mask.Length; i++)
        {
            if (!mask[i])
            {
                continue;
            }

            int x = i % doc.Width;
            int y = i / doc.Width;
            doc.Set(x, y, b, g, r, a);
        }
    }

    public static void ClearMask(IconDocument doc, bool[] mask)
        => FillMask(doc, mask, 0, 0, 0, 0);

    public static bool HasAny(bool[]? mask)
    {
        if (mask is null)
        {
            return false;
        }

        for (int i = 0; i < mask.Length; i++)
        {
            if (mask[i])
            {
                return true;
            }
        }

        return false;
    }

    public static bool WithinTolerance(
        byte b1, byte g1, byte r1, byte a1,
        byte b2, byte g2, byte r2, byte a2,
        int tolerance)
    {
        return Math.Abs(b1 - b2) <= tolerance
            && Math.Abs(g1 - g2) <= tolerance
            && Math.Abs(r1 - r2) <= tolerance
            && Math.Abs(a1 - a2) <= tolerance;
    }
}
