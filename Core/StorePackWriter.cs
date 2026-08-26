using System.IO;

namespace IconMaker.Core;

public static class StorePackWriter
{
    private static readonly (string Name, int Width, int Height)[] Bases =
    [
        ("Square44x44Logo", 44, 44),
        ("StoreLogo", 50, 50),
        ("Square71x71Logo", 71, 71),
        ("Square150x150Logo", 150, 150),
        ("Wide310x150Logo", 310, 150),
        ("Square310x310Logo", 310, 310),
        ("SplashScreen", 620, 300)
    ];

    private static readonly int[] Scales = [100, 125, 150, 200, 400];

    public static IReadOnlyList<string> WriteFolder(string folder, byte[] source, int width, int height)
    {
        Directory.CreateDirectory(folder);
        var written = new List<string>();
        foreach ((string name, int bw, int bh) in Bases)
        {
            foreach (int scale in Scales)
            {
                int tw = Math.Max(1, (int)Math.Round(bw * scale / 100.0));
                int th = Math.Max(1, (int)Math.Round(bh * scale / 100.0));
                byte[] canvas = PlaceCentered(source, width, height, tw, th);
                string file = Path.Combine(folder, $"{name}.scale-{scale}.png");
                PngIo.SaveFile(file, canvas, tw, th);
                written.Add(file);
            }
        }

        return written;
    }

    private static byte[] PlaceCentered(byte[] source, int sw, int sh, int tw, int th)
    {
        int fit = Math.Min(tw, th);
        (byte[] square, _) = SquareFit.Fit(source, sw, sh, fit);
        byte[] dest = new byte[tw * th * 4];
        int ox = (tw - fit) / 2;
        int oy = (th - fit) / 2;
        for (int y = 0; y < fit; y++)
        {
            for (int x = 0; x < fit; x++)
            {
                int si = (y * fit + x) * 4;
                int di = ((oy + y) * tw + (ox + x)) * 4;
                dest[di] = square[si];
                dest[di + 1] = square[si + 1];
                dest[di + 2] = square[si + 2];
                dest[di + 3] = square[si + 3];
            }
        }

        return dest;
    }
}
