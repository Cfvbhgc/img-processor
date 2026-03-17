namespace ImgProcessor.Models;

public enum WatermarkPosition { TopLeft, TopRight, BottomLeft, BottomRight, Center }

public class WatermarkOptions
{
    public string Text { get; set; } = "Watermark";
    public float FontSize { get; set; } = 24f;
    public WatermarkPosition Position { get; set; } = WatermarkPosition.BottomRight;
    public float Opacity { get; set; } = 0.5f;
}
