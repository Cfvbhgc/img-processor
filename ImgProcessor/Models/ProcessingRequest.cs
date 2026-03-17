namespace ImgProcessor.Models;

public class ProcessingRequest
{
    public List<OperationDescriptor> Operations { get; set; } = [];
}

public class OperationDescriptor
{
    public string Type { get; set; } = "";
    public ResizeOptions? Resize { get; set; }
    public WatermarkOptions? Watermark { get; set; }
    public CropOptions? Crop { get; set; }
    public ConvertOptions? Convert { get; set; }
}
