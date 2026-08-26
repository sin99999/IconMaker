using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace IconMaker.Core;

public sealed class LoadedImage
{
    public LoadedImage(byte[] pixels, int width, int height, bool jpegNoAlpha)
    {
        Pixels = pixels;
        Width = width;
        Height = height;
        JpegNoAlpha = jpegNoAlpha;
    }

    public byte[] Pixels { get; }
    public int Width { get; }
    public int Height { get; }
    public bool JpegNoAlpha { get; }
}

public static class ImageLoader
{
    public static LoadedImage Load(string path)
    {
        using var stream = File.OpenRead(path);
        return Load(stream, Path.GetExtension(path));
    }

    public static LoadedImage Load(Stream stream, string? extension)
    {
        string ext = (extension ?? "").ToLowerInvariant();
        if (ext == ".ico")
        {
            return IcoReader.LoadLargest(stream);
        }

        var decoder = BitmapDecoder.Create(
            stream,
            BitmapCreateOptions.PreservePixelFormat,
            BitmapCacheOption.OnLoad);
        BitmapSource frame = decoder.Frames[0];
        var converted = new FormatConvertedBitmap(frame, PixelFormats.Bgra32, null, 0);
        int width = converted.PixelWidth;
        int height = converted.PixelHeight;
        if (width > IconDocument.MaxSide || height > IconDocument.MaxSide)
        {
            throw new InvalidDataException("too-large");
        }

        byte[] pixels = new byte[width * height * 4];
        converted.CopyPixels(pixels, width * 4, 0);
        bool jpeg = ext is ".jpg" or ".jpeg";
        if (jpeg)
        {
            for (int i = 0; i < pixels.Length; i += 4)
            {
                if (pixels[i + 3] < 255)
                {
                    pixels[i] = 255;
                    pixels[i + 1] = 255;
                    pixels[i + 2] = 255;
                }

                pixels[i + 3] = 255;
            }
        }

        return new LoadedImage(pixels, width, height, jpeg);
    }
}
