using IconMaker.Core;

namespace IconMaker.Tests;

public sealed class DocumentTests
{
    [Fact]
    public void Undo_RestoresPixels()
    {
        var doc = new IconDocument(2, 2);
        doc.Set(0, 0, 1, 2, 3, 255);
        doc.Snapshot();
        doc.Set(0, 0, 9, 9, 9, 255);
        Assert.True(doc.Undo());
        doc.Get(0, 0, out byte b, out byte g, out byte r, out byte a);
        Assert.Equal(1, b);
        Assert.Equal(2, g);
        Assert.Equal(3, r);
        Assert.Equal(255, a);
    }
}
