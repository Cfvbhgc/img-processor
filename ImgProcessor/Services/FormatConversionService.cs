using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Bmp;
using SixLabors.ImageSharp.Formats.Gif;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Webp;

namespace ImgProcessor.Services;

public class FormatConversionService
{
    public static readonly string[] SupportedFormats = ["png", "jpeg", "webp", "bmp", "gif"];

    public byte[] Convert(Image img, string format, int jpegQuality = 85)
    {
        using var ms = new MemoryStream();
        IImageEncoder enc = format.ToLowerInvariant() switch
        {
            "png" => new PngEncoder(),
            "jpeg" or "jpg" => new JpegEncoder { Quality = jpegQuality },
            "webp" => new WebpEncoder(),
            "bmp" => new BmpEncoder(),
            "gif" => new GifEncoder(),
            _ => throw new ArgumentException($"Unsupported format: {format}")
        };
        img.Save(ms, enc);
        return ms.ToArray();
    }

    public string GetContentType(string format) => format.ToLowerInvariant() switch
    {
        "png" => "image/png",
        "jpeg" or "jpg" => "image/jpeg",
        "webp" => "image/webp",
        "bmp" => "image/bmp",
        "gif" => "image/gif",
        _ => "application/octet-stream"
    };
}
