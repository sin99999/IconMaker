namespace IconMaker.Core;

public static class PaintOps
{
    public static void Brush(
        IconDocument doc,
        int cx,
        int cy,
        int size,
        byte b,
        byte g,
        byte r,
        byte a)
    {
        int half = Math.Max(1, size) / 2;
        int start = size % 2 == 0 ? 1 - half : -half;
        for (int dy = start; dy < start + size; dy++)
        {
            for (int dx = start; dx < start + size; dx++)
            {
                int x = cx + dx;
                int y = cy + dy;
                if (x < 0 || y < 0 || x >= doc.Width || y >= doc.Height)
                {
                    continue;
                }

                doc.Set(x, y, b, g, r, a);
            }
        }
    }

    public static void Flood(IconDocument doc, int sx, int sy, byte b, byte g, byte r, byte a)
    {
        if (sx < 0 || sy < 0 || sx >= doc.Width || sy >= doc.Height)
        {
            return;
        }

        doc.Get(sx, sy, out byte tb, out byte tg, out byte tr, out byte ta);
        if (tb == b && tg == g && tr == r && ta == a)
        {
            return;
        }

        var stack = new Stack<(int X, int Y)>();
        stack.Push((sx, sy));
        bool[] seen = new bool[doc.Width * doc.Height];

        while (stack.Count > 0)
        {
            (int x, int y) = stack.Pop();
            if (x < 0 || y < 0 || x >= doc.Width || y >= doc.Height)
            {
                continue;
            }

            int idx = y * doc.Width + x;
            if (seen[idx])
            {
                continue;
            }

            doc.Get(x, y, out byte pb, out byte pg, out byte pr, out byte pa);
            if (pb != tb || pg != tg || pr != tr || pa != ta)
            {
                continue;
            }

            seen[idx] = true;
            doc.Set(x, y, b, g, r, a);
            stack.Push((x + 1, y));
            stack.Push((x - 1, y));
            stack.Push((x, y + 1));
            stack.Push((x, y - 1));
        }
    }
}
