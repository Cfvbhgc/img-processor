# ImgProcessor — Image Processing API

REST API for batch image processing: resize, watermark, crop, format conversion.

## Features
- Resize images with aspect ratio preservation
- Add text watermarks with configurable position and opacity
- Crop images to specified region
- Convert between formats (PNG, JPEG, WebP, BMP, GIF)
- Batch processing: chain multiple operations
- Swagger documentation

## Tech Stack
- .NET 8 Web API
- SixLabors.ImageSharp for image manipulation
- Swashbuckle (Swagger)

## Build & Run
```bash
cd ImgProcessor
dotnet restore
dotnet build
dotnet run
```
Swagger UI: https://localhost:5001/swagger

## API Endpoints
| Method | Endpoint | Description |
|--------|---------|-------------|
| POST | /api/process/resize | Resize image |
| POST | /api/process/watermark | Add watermark |
| POST | /api/process/crop | Crop image |
| POST | /api/process/convert | Convert format |
| POST | /api/process/batch | Chain operations |
| GET | /api/process/formats | List supported formats |

## Example: Resize
```bash
curl -X POST https://localhost:5001/api/process/resize \
  -F "file=@photo.jpg" \
  -F "width=800" \
  -F "height=600" \
  -F "maintainAspectRatio=true" \
  --output resized.jpg
```
