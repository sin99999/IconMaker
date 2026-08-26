using System.Windows;
using System.Windows.Media;
using IconMaker.Core;

namespace IconMaker.Tests;

public sealed class PixelCanvasTests
{
    [Fact]
    public void Display_UsesNearestNeighbor()
    {
        Sta.Run(() =>
        {
            var canvas = new global::IconMaker.PixelCanvas();
            Assert.Equal(BitmapScalingMode.NearestNeighbor, RenderOptions.GetBitmapScalingMode(canvas));
            var doc = new IconDocument(4, 4);
            canvas.Attach(doc);
            Assert.Equal(BitmapScalingMode.NearestNeighbor, RenderOptions.GetBitmapScalingMode(canvas));
        });
    }

    [Fact]
    public void SizeChange_FitsInsteadOfKeepingHugeZoom()
    {
        Sta.Run(() =>
        {
            var canvas = new global::IconMaker.PixelCanvas
            {
                Width = 400,
                Height = 400
            };
            canvas.Measure(new Size(400, 400));
            canvas.Arrange(new Rect(0, 0, 400, 400));
            var doc = new IconDocument(4, 4);
            canvas.Attach(doc);
            Assert.True(canvas.Zoom > 10);
            doc.Replace(new byte[2048 * 2048 * 4], 2048, 2048);
            canvas.Reload();
            Assert.True(canvas.Zoom < 1);
        });
    }
}
