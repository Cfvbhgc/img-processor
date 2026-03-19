using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.Processing;
using SixLabors.Fonts;
using ImgProcessor.Models;

namespace ImgProcessor.Services;

public class WatermarkService
{
    public void AddWatermark(Image img, WatermarkOptions opts)
    {
        var font = SystemFonts.CreateFont("Arial", opts.FontSize);
        var color = Color.White.WithAlpha(opts.Opacity);
        var rendered = TextMeasurer.MeasureSize(opts.Text, new TextOptions(font));

        var pt = opts.Position switch
        {
            WatermarkPosition.TopLeft => new PointF(10, 10),
            WatermarkPosition.TopRight => new PointF(img.Width - rendered.Width - 10, 10),
            WatermarkPosition.BottomLeft => new PointF(10, img.Height - rendered.Height - 10),
            WatermarkPosition.BottomRight => new PointF(img.Width - rendered.Width - 10, img.Height - rendered.Height - 10),
            _ => new PointF((img.Width - rendered.Width) / 2, (img.Height - rendered.Height) / 2)
        };

        img.Mutate(x => x.DrawText(opts.Text, font, color, pt));
    }
}
