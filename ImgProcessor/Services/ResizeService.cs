using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using ImgProcessor.Models;

namespace ImgProcessor.Services;

public class ResizeService
{
    public void Resize(Image img, ResizeOptions opts)
    {
        var w = opts.Width ?? 0;
        var h = opts.Height ?? 0;

        if (opts.MaintainAspectRatio)
        {
            if (w > 0 && h == 0) h = (int)(img.Height * ((float)w / img.Width));
            else if (h > 0 && w == 0) w = (int)(img.Width * ((float)h / img.Height));
            else if (w > 0 && h > 0)
            {
                var ratio = Math.Min((float)w / img.Width, (float)h / img.Height);
                w = (int)(img.Width * ratio);
                h = (int)(img.Height * ratio);
            }
        }

        if (w <= 0) w = img.Width;
        if (h <= 0) h = img.Height;

        img.Mutate(x => x.Resize(w, h));
    }
}
