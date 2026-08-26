using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace IconMaker.Core;

public readonly struct IcoFrame
{
    public IcoFrame(int width, int height, int offset, int length)
    {
        Width = width;
        Height = height;
        Offset = offset;
        Length = length;
    }

    public int Width { get; }
    public int Height { get; }
    public int Offset { get; }
    public int Length { get; }
}

public static class IcoReader
{
    public static IReadOnlyList<IcoFrame> List(byte[] file)
    {
        if (file.Length < 6)
        {
            throw new InvalidDataException("ico");
        }

        ushort type = BitConverter.ToUInt16(file, 2);
        ushort count = BitConverter.ToUInt16(file, 4);
        if (type != 1 || count == 0)
        {
            throw new InvalidDataException("ico");
        }

        var frames = new List<IcoFrame>(count);
        for (int i = 0; i < count; i++)
        {
            int entry = 6 + i * 16;
            int w = file[entry];
            int h = file[entry + 1];
            if (w == 0)
            {
                w = 256;
            }

            if (h == 0)
            {
                h = 256;
            }

            int bytes = BitConverter.ToInt32(file, entry + 8);
            int offset = BitConverter.ToInt32(file, entry + 12);
            frames.Add(new IcoFrame(w, h, offset, bytes));
        }

        return frames;
    }

    public static LoadedImage LoadLargest(Stream stream)
    {
        byte[] file = ReadAll(stream);
        IReadOnlyList<IcoFrame> frames = List(file);
        IcoFrame best = frames[0];
        foreach (IcoFrame frame in frames)
        {
            if (frame.Width * frame.Height > best.Width * best.Height)
            {
                best = frame;
            }
        }

        return Decode(file, best);
    }

    public static LoadedImage Decode(byte[] file, IcoFrame frame)
    {
        byte[] blob = new byte[frame.Length];
        Buffer.BlockCopy(file, frame.Offset, blob, 0, frame.Length);
        if (blob.Length >= 8 && blob[0] == 0x89 && blob[1] == 0x50)
        {
            return FromPng(blob);
        }

        return FromBmp(blob, frame.Width);
    }

    private static byte[] ReadAll(Stream stream)
    {
        using var input = new MemoryStream();
        stream.CopyTo(input);
        return input.ToArray();
    }

    private static LoadedImage FromPng(byte[] png)
    {
        using var stream = new MemoryStream(png);
        var decoder = new PngBitmapDecoder(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
        BitmapSource frame = decoder.Frames[0];
        var converted = new FormatConvertedBitmap(frame, PixelFormats.Bgra32, null, 0);
        int w = converted.PixelWidth;
        int h = converted.PixelHeight;
        byte[] pixels = new byte[w * h * 4];
        converted.CopyPixels(pixels, w * 4, 0);
        return new LoadedImage(pixels, w, h, false);
    }

    private static LoadedImage FromBmp(byte[] dib, int size)
    {
        int header = BitConverter.ToInt32(dib, 0);
        int bitCount = BitConverter.ToUInt16(dib, 14);
        byte[] pixels = new byte[size * size * 4];
        if (bitCount == 32 && header >= 40)
        {
            int xorStride = size * 4;
            int start = header;
            for (int y = 0; y < size; y++)
            {
                int srcY = size - 1 - y;
                Buffer.BlockCopy(dib, start + srcY * xorStride, pixels, y * xorStride, xorStride);
            }
        }

        return new LoadedImage(pixels, size, size, false);
    }
}
