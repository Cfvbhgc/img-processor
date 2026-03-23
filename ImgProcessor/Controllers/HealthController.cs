using Microsoft.AspNetCore.Mvc;

namespace ImgProcessor.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    static readonly DateTime StartTime = DateTime.UtcNow;

    [HttpGet]
    public IActionResult Get() => Ok(new
    {
        Status = "OK",
        Uptime = (DateTime.UtcNow - StartTime).ToString(),
        Timestamp = DateTime.UtcNow
    });
}
