using Microsoft.AspNetCore.Mvc;

namespace MeteorologicalHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "API is running",
            time = DateTime.UtcNow
        });
    }
}