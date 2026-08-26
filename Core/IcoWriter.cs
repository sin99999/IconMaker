using System.IO;

namespace IconMaker.Core;

public static class IcoWriter
{
    public static readonly int[] DefaultSizes = [16, 32, 48, 256];

    public static byte[] Write(byte[] source, int width, int height, IReadOnlyList<int>? sizes = null)
    {
        int[] list = sizes is null ? DefaultSizes : [.. sizes];
        var blobs = new List<(int Size, byte[] Bytes)>();
        foreach (int size in list)
        {
            (byte[] square, _) = SquareFit.Fit(source, width, height, size);
            blobs.Add((size, size >= 256 ? PngIo.Encode(square, size, size) : EncodeBmp(square, size)));
        }

        using var output = new MemoryStream();
        using var writer = new BinaryWriter(output);
        writer.Write((ushort)0);
        writer.Write((ushort)1);
        writer.Write((ushort)blobs.Count);
        int offset = 6 + 16 * blobs.Count;
        var offsets = new List<int>();
        foreach ((int size, byte[] bytes) in blobs)
        {
            offsets.Add(offset);
            offset += bytes.Length;
        }

        for (int i = 0; i < blobs.Count; i++)
        {
            int size = blobs[i].Size;
            byte dim = size >= 256 ? (byte)0 : (byte)size;
            writer.Write(dim);
            writer.Write(dim);
            writer.Write((byte)0);
            writer.Write((byte)0);
            writer.Write((ushort)1);
            writer.Write((ushort)32);
            writer.Write(blobs[i].Bytes.Length);
            writer.Write(offsets[i]);
        }

        foreach ((_, byte[] bytes) in blobs)
        {
            writer.Write(bytes);
        }

        return output.ToArray();
    }

    public static void SaveFile(string path, byte[] source, int width, int height)
        => File.WriteAllBytes(path, Write(source, width, height));

    private static byte[] EncodeBmp(byte[] bgra, int size)
    {
        int xorStride = size * 4;
        int andStride = ((size + 31) / 32) * 4;
        int xorLen = xorStride * size;
        int andLen = andStride * size;
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write(40);
        writer.Write(size);
        writer.Write(size * 2);
        writer.Write((ushort)1);
        writer.Write((ushort)32);
        writer.Write(0);
        writer.Write(xorLen + andLen);
        writer.Write(0);
        writer.Write(0);
        writer.Write(0);
        writer.Write(0);

        for (int y = size - 1; y >= 0; y--)
        {
            writer.Write(bgra, y * xorStride, xorStride);
        }

        byte[] andRow = new byte[andStride];
        for (int y = size - 1; y >= 0; y--)
        {
            Array.Clear(andRow);
            for (int x = 0; x < size; x++)
            {
                byte a = bgra[(y * size + x) * 4 + 3];
                if (a < 128)
                {
                    andRow[x / 8] |= (byte)(0x80 >> (x % 8));
                }
            }

            writer.Write(andRow);
        }

        return stream.ToArray();
    }
}
