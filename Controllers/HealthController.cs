using Microsoft.AspNetCore.Mvc;

namespace MyVectorStore.Controllers;

[ApiController]
[Route("")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok("Hello World!");
}
