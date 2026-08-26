using System.IO;
using IconMaker.Core;

namespace IconMaker.Tests;

public sealed class IcoTests
{
    [Fact]
    public void WriteThenList_HasFourSizes()
    {
        Sta.Run(() =>
        {
            byte[] src = AppMark.Pixels256();
            byte[] ico = IcoWriter.Write(src, 256, 256);
            IReadOnlyList<IcoFrame> frames = IcoReader.List(ico);
            Assert.Equal(4, frames.Count);
            Assert.Contains(frames, f => f.Width == 16);
            Assert.Contains(frames, f => f.Width == 32);
            Assert.Contains(frames, f => f.Width == 48);
            Assert.Contains(frames, f => f.Width == 256);
            LoadedImage loaded = IcoReader.Decode(ico, frames.First(f => f.Width == 256));
            Assert.Equal(256, loaded.Width);
            int i = (32 * 256 + 32) * 4;
            Assert.Equal(32, loaded.Pixels[i]);
            Assert.Equal(64, loaded.Pixels[i + 1]);
            Assert.Equal(110, loaded.Pixels[i + 2]);
            Assert.Equal(255, loaded.Pixels[i + 3]);
        });
    }

    [Fact]
    public void WriteAppIcon_TempFile()
    {
        Sta.Run(() =>
        {
            string path = Path.Combine(Path.GetTempPath(), "IconMakerTests", Guid.NewGuid().ToString("N") + ".ico");
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            AppMark.WriteIco(path);
            Assert.True(File.Exists(path));
            Assert.True(new FileInfo(path).Length > 0);
        });
    }
}
