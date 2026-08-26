using System.IO;
using IconMaker.Core;

namespace IconMaker.Tests;

public sealed class StorePackTests
{
    [Fact]
    public void WritesScaleFiles()
    {
        Sta.Run(() =>
        {
            string folder = Path.Combine(Path.GetTempPath(), "IconMakerTests", Guid.NewGuid().ToString("N"));
            byte[] src = new byte[16 * 16 * 4];
            src[3] = 255;
            IReadOnlyList<string> files = StorePackWriter.WriteFolder(folder, src, 16, 16);
            Assert.Equal(7 * 5, files.Count);
            Assert.Contains(files, f => f.Contains("Square44x44Logo.scale-100.png", StringComparison.Ordinal));
            Assert.Contains(files, f => f.Contains("SplashScreen.scale-400.png", StringComparison.Ordinal));
        });
    }
}
