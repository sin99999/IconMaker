using IconMaker.Core;

namespace IconMaker.Tests;

public sealed class CanvasPadTests
{
    [Fact]
    public void PadCenter_KeepsPixelAndCenters()
    {
        var src = new byte[2 * 2 * 4];
        src[0] = 10;
        src[1] = 20;
        src[2] = 30;
        src[3] = 255;

        (byte[] dest, int w, int h) = CanvasPad.PadCenter(src, 2, 2, 4, 4);
        Assert.Equal(4, w);
        Assert.Equal(4, h);

        // offset (1,1): top-left source pixel lands at (1,1)
        int di = (1 * 4 + 1) * 4;
        Assert.Equal(10, dest[di]);
        Assert.Equal(20, dest[di + 1]);
        Assert.Equal(30, dest[di + 2]);
        Assert.Equal(255, dest[di + 3]);
        Assert.Equal(0, dest[0]);
        Assert.Equal(0, dest[3]);
    }

    [Fact]
    public void AddMargins_ExpandsWithoutStretch()
    {
        var src = new byte[1 * 1 * 4];
        src[0] = 1;
        src[1] = 2;
        src[2] = 3;
        src[3] = 255;

        (byte[] dest, int w, int h) = CanvasPad.AddMargins(src, 1, 1, left: 2, top: 1, right: 3, bottom: 4);
        Assert.Equal(6, w);
        Assert.Equal(6, h);

        int di = (1 * 6 + 2) * 4;
        Assert.Equal(1, dest[di]);
        Assert.Equal(2, dest[di + 1]);
        Assert.Equal(3, dest[di + 2]);
        Assert.Equal(255, dest[di + 3]);
        Assert.Equal(0, dest[3]);
    }

    [Fact]
    public void English_HasResizeModeStrings()
    {
        UiStrings text = UiStrings.For(UiLanguage.English);
        Assert.False(string.IsNullOrEmpty(text.ResizeModePadCenter));
        Assert.False(string.IsNullOrEmpty(text.ResizeModeAddMargins));
        Assert.Equal("Top", text.MarginTop);
    }
}
