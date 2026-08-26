using IconMaker.Core;

namespace IconMaker.Tests;

public sealed class SquareFitTests
{
    [Fact]
    public void NonSquare_CentersOnLongSide()
    {
        byte[] src = new byte[4 * 2 * 4];
        src[0] = 10;
        src[1] = 20;
        src[2] = 30;
        src[3] = 255;
        (byte[] square, int size) = SquareFit.Fit(src, 4, 2, 4);
        Assert.Equal(4, size);
        int i = (1 * 4 + 0) * 4;
        Assert.Equal(10, square[i]);
        Assert.Equal(20, square[i + 1]);
        Assert.Equal(30, square[i + 2]);
        Assert.Equal(255, square[i + 3]);
    }
}
