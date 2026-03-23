using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SixLabors.ImageSharp;
using ImgProcessor.Models;
using ImgProcessor.Services;

namespace ImgProcessor.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProcessController(ImageProcessingService svc, FormatConversionService fmtSvc) : ControllerBase
{
    [HttpPost("resize")]
    public async Task<IActionResult> Resize(IFormFile file, [FromForm] int? width, [FromForm] int? height, [FromForm] bool maintainAspectRatio = true)
    {
        if (file is null || file.Length == 0) return BadRequest("No file");
        var opts = new ResizeOptions { Width = width, Height = height, MaintainAspectRatio = maintainAspectRatio };
        var ops = new List<OperationDescriptor> { new() { Type = "resize", Resize = opts } };
        return await Process(file, ops);
    }

    [HttpPost("watermark")]
    public async Task<IActionResult> Watermark(IFormFile file, [FromForm] string text = "Watermark",
        [FromForm] float fontSize = 24, [FromForm] WatermarkPosition position = WatermarkPosition.BottomRight,
        [FromForm] float opacity = 0.5f)
    {
        if (file is null || file.Length == 0) return BadRequest("No file");
        var opts = new WatermarkOptions { Text = text, FontSize = fontSize, Position = position, Opacity = opacity };
        var ops = new List<OperationDescriptor> { new() { Type = "watermark", Watermark = opts } };
        return await Process(file, ops);
    }

    [HttpPost("crop")]
    public async Task<IActionResult> Crop(IFormFile file, [FromForm] int x, [FromForm] int y,
        [FromForm] int width, [FromForm] int height)
    {
        if (file is null || file.Length == 0) return BadRequest("No file");
        var opts = new CropOptions { X = x, Y = y, Width = width, Height = height };
        var ops = new List<OperationDescriptor> { new() { Type = "crop", Crop = opts } };
        return await Process(file, ops);
    }

    [HttpPost("convert")]
    public async Task<IActionResult> Convert(IFormFile file, [FromForm] string targetFormat = "png")
    {
        if (file is null || file.Length == 0) return BadRequest("No file");
        var opts = new ConvertOptions { TargetFormat = targetFormat };
        var ops = new List<OperationDescriptor> { new() { Type = "convert", Convert = opts } };
        return await Process(file, ops);
    }

    [HttpPost("batch")]
    public async Task<IActionResult> Batch(IFormFile file, [FromForm] string operations)
    {
        if (file is null || file.Length == 0) return BadRequest("No file");
        if (string.IsNullOrEmpty(operations)) return BadRequest("No operations");
        var ops = JsonSerializer.Deserialize<List<OperationDescriptor>>(operations,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? [];
        return await Process(file, ops);
    }

    [HttpGet("formats")]
    public IActionResult Formats() => Ok(FormatConversionService.SupportedFormats);

    async Task<IActionResult> Process(IFormFile file, List<OperationDescriptor> ops)
    {
        var sw = Stopwatch.StartNew();
        using var stream = file.OpenReadStream();
        var (data, fmt) = await svc.ProcessAsync(stream, ops);
        sw.Stop();

        using var resultImg = Image.Load(data);
        Response.Headers.Append("X-Processing-Result",
            JsonSerializer.Serialize(new ProcessingResult
            {
                OriginalSize = file.Length,
                ProcessedSize = data.Length,
                Format = fmt,
                Width = resultImg.Width,
                Height = resultImg.Height,
                ProcessingTimeMs = sw.ElapsedMilliseconds
            }));

        return File(data, fmtSvc.GetContentType(fmt), $"processed.{fmt}");
    }
}
