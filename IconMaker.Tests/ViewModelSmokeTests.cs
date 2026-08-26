using System.IO;
using IconMaker.Core;

namespace IconMaker.Tests;

public sealed class ViewModelSmokeTests
{
    [Fact]
    public void NewPaintSavePng_WritesFile()
    {
        Sta.Run(() =>
        {
            var vm = new MainViewModel(LanguageStore.Memory());
            Assert.Equal(256, vm.Document.Width);
            vm.NewCanvas(4, 4);
            vm.Tool = PaintTool.Pencil;
            vm.R = 255;
            vm.G = 128;
            vm.B = 0;
            vm.BeginStroke(0, 0);
            vm.EndStroke();
            vm.Document.Get(0, 0, out byte b, out byte g, out byte r, out byte a);
            Assert.Equal(0, b);
            Assert.Equal(128, g);
            Assert.Equal(255, r);
            Assert.Equal(255, a);
            string path = Path.Combine(Path.GetTempPath(), "IconMakerTests", Guid.NewGuid().ToString("N") + ".png");
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            vm.SavePngAsync(path).GetAwaiter().GetResult();
            Assert.True(File.Exists(path));
            Assert.True(new FileInfo(path).Length > 0);
            Assert.False(vm.Dirty);
        });
    }
}
