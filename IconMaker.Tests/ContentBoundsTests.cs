using IconMaker.Core;

namespace IconMaker.Tests;

public sealed class ContentBoundsTests
{
    [Fact]
    public void Trim_RemovesTransparentMargin()
    {
        var doc = new IconDocument(4, 4);
        doc.Set(1, 1, 0, 0, 255, 255);
        doc.Set(2, 2, 0, 255, 0, 255);

        var trimmed = ContentBounds.Trim(doc.Pixels, 4, 4);
        Assert.NotNull(trimmed);
        Assert.Equal(2, trimmed.Value.Width);
        Assert.Equal(2, trimmed.Value.Height);
    }

    [Fact]
    public void Trim_Empty_ReturnsNull()
    {
        var doc = new IconDocument(3, 3);
        Assert.Null(ContentBounds.Trim(doc.Pixels, 3, 3));
    }

    [Fact]
    public void FitToCanvas_KeepsCanvasSize()
    {
        var doc = new IconDocument(8, 8);
        doc.Set(3, 3, 1, 2, 3, 255);

        var fitted = ContentBounds.FitToCanvas(
            doc.Pixels, 8, 8, 8, 8, SampleMode.Nearest);
        Assert.NotNull(fitted);
        Assert.Equal(8, fitted.Value.Width);
        Assert.Equal(8, fitted.Value.Height);
        // 中央付近に不透明がある
        bool any = false;
        for (int i = 3; i < fitted.Value.Pixels.Length; i += 4)
        {
            if (fitted.Value.Pixels[i] > 0)
            {
                any = true;
                break;
            }
        }

        Assert.True(any);
    }
}
