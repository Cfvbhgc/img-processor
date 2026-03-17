namespace ImgProcessor.Models;

public class ResizeOptions
{
    public int? Width { get; set; }
    public int? Height { get; set; }
    public bool MaintainAspectRatio { get; set; } = true;
}
