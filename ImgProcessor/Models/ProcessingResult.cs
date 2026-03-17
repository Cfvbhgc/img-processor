namespace ImgProcessor.Models;

public class ProcessingResult
{
    public long OriginalSize { get; set; }
    public long ProcessedSize { get; set; }
    public string Format { get; set; } = "";
    public int Width { get; set; }
    public int Height { get; set; }
    public long ProcessingTimeMs { get; set; }
}
