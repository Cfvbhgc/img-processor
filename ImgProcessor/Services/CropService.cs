using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using ImgProcessor.Models;

namespace ImgProcessor.Services;

public class CropService
{
    public void Crop(Image img, CropOptions opts) =>
        img.Mutate(x => x.Crop(new Rectangle(opts.X, opts.Y, opts.Width, opts.Height)));
}
