using Microsoft.AspNetCore.Mvc;

namespace CNPM.SUM._2026.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "healthy",
            service = "CNPM.SUM.2026.Api",
            timestampUtc = DateTime.UtcNow
        });
    }
}
