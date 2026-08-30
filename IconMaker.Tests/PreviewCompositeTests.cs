using IconMaker.Core;

namespace IconMaker.Tests;

public sealed class PreviewCompositeTests
{
    [Fact]
    public void OntoSolid_TransparentBecomesBackground()
    {
        byte[] src = new byte[4];
        byte[] dest = PreviewComposite.OntoSolid(src, 1, 1, 0, 0, 0);
        Assert.Equal(0, dest[0]);
        Assert.Equal(0, dest[1]);
        Assert.Equal(0, dest[2]);
        Assert.Equal(255, dest[3]);
    }

    [Fact]
    public void OntoSolid_OpaqueKeepsForeground()
    {
        byte[] src = [10, 20, 30, 255];
        byte[] dest = PreviewComposite.OntoSolid(src, 1, 1, 255, 255, 255);
        Assert.Equal(10, dest[0]);
        Assert.Equal(20, dest[1]);
        Assert.Equal(30, dest[2]);
        Assert.Equal(255, dest[3]);
    }
}
