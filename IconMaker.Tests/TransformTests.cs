using IconMaker.Core;

namespace IconMaker.Tests;

public sealed class TransformTests
{
    [Fact]
    public void Nearest_2x2To4x4_KeepsBlock()
    {
        byte[] src = new byte[2 * 2 * 4];
        src[0] = 5;
        src[3] = 255;
        (byte[] dest, int w, int h) = ImageTransform.Resize(src, 2, 2, 4, 4, SampleMode.Nearest);
        Assert.Equal(4, w);
        Assert.Equal(4, h);
        Assert.Equal(5, dest[0]);
        Assert.Equal(5, dest[4]);
        Assert.Equal(5, dest[(1 * 4) * 4]);
    }

    [Fact]
    public void Nearest_4To2048_SolidBlocks()
    {
        byte[] src = new byte[4 * 4 * 4];
        src[0] = 10;
        src[1] = 20;
        src[2] = 30;
        src[3] = 255;
        (byte[] dest, int w, int h) = ImageTransform.Resize(src, 4, 4, 2048, 2048, SampleMode.Nearest);
        Assert.Equal(2048, w);
        Assert.Equal(2048, h);
        int mid = (256 * 2048 + 256) * 4;
        Assert.Equal(10, dest[mid]);
        Assert.Equal(20, dest[mid + 1]);
        Assert.Equal(30, dest[mid + 2]);
        Assert.Equal(255, dest[mid + 3]);
        int nextBlock = (512 * 2048 + 256) * 4;
        Assert.Equal(0, dest[nextBlock + 3]);
    }

    [Fact]
    public void Rotate45_GrowsCanvas()
    {
        byte[] src = new byte[4 * 4 * 4];
        src[3] = 255;
        (byte[] _, int w, int h) = ImageTransform.Rotate45Clockwise(src, 4, 4);
        Assert.True(w > 4);
        Assert.True(h > 4);
    }

    [Fact]
    public void Rotate45_AntiAliasesEdge()
    {
        byte[] src = new byte[8 * 8 * 4];
        for (int y = 2; y < 6; y++)
        {
            for (int x = 2; x < 6; x++)
            {
                int i = (y * 8 + x) * 4;
                src[i] = 40;
                src[i + 1] = 80;
                src[i + 2] = 200;
                src[i + 3] = 255;
            }
        }

        (byte[] dest, int w, int h) = ImageTransform.Rotate45Clockwise(src, 8, 8);
        bool solid = false;
        bool partial = false;
        for (int i = 3; i < dest.Length; i += 4)
        {
            byte a = dest[i];
            if (a == 255)
            {
                solid = true;
            }
            else if (a is > 0 and < 255)
            {
                partial = true;
            }
        }

        Assert.True(w > 8);
        Assert.True(solid);
        Assert.True(partial);
    }
}
