using SixLabors.ImageSharp;
using ImgProcessor.Models;

namespace ImgProcessor.Services;

public class ImageProcessingService(
    ResizeService resize,
    WatermarkService watermark,
    CropService crop,
    FormatConversionService convert)
{
    public async Task<(byte[] Data, string Format)> ProcessAsync(Stream input, List<OperationDescriptor> ops)
    {
        using var img = await Image.LoadAsync(input);
        var fmt = "png";

        foreach (var op in ops)
        {
            switch (op.Type.ToLowerInvariant())
            {
                case "resize" when op.Resize is not null:
                    resize.Resize(img, op.Resize);
                    break;
                case "watermark" when op.Watermark is not null:
                    watermark.AddWatermark(img, op.Watermark);
                    break;
                case "crop" when op.Crop is not null:
                    crop.Crop(img, op.Crop);
                    break;
                case "convert" when op.Convert is not null:
                    fmt = op.Convert.TargetFormat;
                    break;
            }
        }

        return (convert.Convert(img, fmt), fmt);
    }
}
