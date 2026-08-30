namespace IconMaker.Core;

/// <summary>透過付き画素を単色背景の上に乗せる（プレビュー用）。</summary>
public static class PreviewComposite
{
    public static byte[] OntoSolid(byte[] source, int width, int height, byte b, byte g, byte r)
    {
        int n = width * height;
        byte[] dest = new byte[n * 4];
        for (int i = 0; i < n; i++)
        {
            int o = i * 4;
            byte sb = source[o];
            byte sg = source[o + 1];
            byte sr = source[o + 2];
            byte sa = source[o + 3];
            if (sa == 0)
            {
                dest[o] = b;
                dest[o + 1] = g;
                dest[o + 2] = r;
                dest[o + 3] = 255;
                continue;
            }

            if (sa == 255)
            {
                dest[o] = sb;
                dest[o + 1] = sg;
                dest[o + 2] = sr;
                dest[o + 3] = 255;
                continue;
            }

            int a = sa;
            int inv = 255 - a;
            dest[o] = (byte)((sb * a + b * inv) / 255);
            dest[o + 1] = (byte)((sg * a + g * inv) / 255);
            dest[o + 2] = (byte)((sr * a + r * inv) / 255);
            dest[o + 3] = 255;
        }

        return dest;
    }
}
