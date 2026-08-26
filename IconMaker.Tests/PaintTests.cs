using IconMaker.Core;

namespace IconMaker.Tests;

public sealed class PaintTests
{
    [Fact]
    public void Flood_FillsConnected()
    {
        var doc = new IconDocument(3, 1);
        PaintOps.Flood(doc, 0, 0, 0, 0, 255, 255);
        doc.Get(2, 0, out byte b, out byte g, out byte r, out byte a);
        Assert.Equal(0, b);
        Assert.Equal(0, g);
        Assert.Equal(255, r);
        Assert.Equal(255, a);
    }

    [Fact]
    public void Eraser_MakesTransparent()
    {
        var doc = new IconDocument(4, 4);
        PaintOps.Brush(doc, 1, 1, 1, 10, 20, 30, 255);
        PaintOps.Brush(doc, 1, 1, 1, 0, 0, 0, 0);
        doc.Get(1, 1, out _, out _, out _, out byte a);
        Assert.Equal(0, a);
    }
}
