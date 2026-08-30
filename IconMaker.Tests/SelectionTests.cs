using IconMaker.Core;

namespace IconMaker.Tests;

public sealed class SelectionTests
{
    [Fact]
    public void Wand_SelectsConnectedSameColor()
    {
        var doc = new IconDocument(3, 1);
        doc.Set(0, 0, 0, 0, 255, 255);
        doc.Set(1, 0, 0, 0, 255, 255);
        doc.Set(2, 0, 0, 255, 0, 255);

        bool[] mask = SelectionOps.Wand(doc, 0, 0, 0);
        Assert.True(mask[0]);
        Assert.True(mask[1]);
        Assert.False(mask[2]);
    }

    [Fact]
    public void Wand_ToleranceIncludesNearbyColors()
    {
        var doc = new IconDocument(2, 1);
        doc.Set(0, 0, 0, 0, 200, 255);
        doc.Set(1, 0, 0, 0, 210, 255);

        bool[] tight = SelectionOps.Wand(doc, 0, 0, 0);
        Assert.True(tight[0]);
        Assert.False(tight[1]);

        bool[] loose = SelectionOps.Wand(doc, 0, 0, 20);
        Assert.True(loose[0]);
        Assert.True(loose[1]);
    }

    [Fact]
    public void ClearMask_MakesSelectedTransparent()
    {
        var doc = new IconDocument(2, 1);
        doc.Set(0, 0, 1, 2, 3, 255);
        doc.Set(1, 0, 4, 5, 6, 255);
        bool[] mask = [true, false];
        SelectionOps.ClearMask(doc, mask);
        doc.Get(0, 0, out _, out _, out _, out byte a0);
        doc.Get(1, 0, out byte b, out _, out _, out byte a1);
        Assert.Equal(0, a0);
        Assert.Equal(255, a1);
        Assert.Equal(4, b);
    }

    [Fact]
    public void FillMask_PaintsSelectedOnly()
    {
        var doc = new IconDocument(2, 1);
        bool[] mask = [false, true];
        SelectionOps.FillMask(doc, mask, 9, 8, 7, 255);
        doc.Get(0, 0, out _, out _, out _, out byte a0);
        doc.Get(1, 0, out byte b, out byte g, out byte r, out byte a1);
        Assert.Equal(0, a0);
        Assert.Equal(9, b);
        Assert.Equal(8, g);
        Assert.Equal(7, r);
        Assert.Equal(255, a1);
    }

    [Fact]
    public void FromRect_FillsInclusiveBlock()
    {
        bool[] mask = SelectionOps.FromRect(4, 4, 1, 1, 2, 2);
        Assert.True(mask[1 * 4 + 1]);
        Assert.True(mask[2 * 4 + 2]);
        Assert.False(mask[0]);
        Assert.False(mask[3 * 4 + 3]);
    }

    [Fact]
    public void FromLasso_SelectsInsideTriangle()
    {
        var points = new List<(int X, int Y)> { (0, 0), (4, 0), (0, 4) };
        bool[] mask = SelectionOps.FromLasso(5, 5, points);
        Assert.True(mask[1 * 5 + 1]);
        Assert.False(mask[4 * 5 + 4]);
    }
}
